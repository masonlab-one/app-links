using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace MasonLab.AspNetCore.AppLinks;

/// <summary>
/// Refuses a configuration that Android or Apple would ignore without a word: a malformed package name, fingerprint,
/// app id or path, or an app listed twice. Runs at startup. Each message names the entry by the key it was bound from
/// (or its list position when set in code) and by its package name or app id.
/// </summary>
internal sealed partial class AppLinksOptionsValidator(AppLinksSource source, ILogger<AppLinksOptionsValidator>? logger = null)
    : IValidateOptions<AppLinksOptions>
{
    private readonly ILogger logger = logger ?? NullLogger<AppLinksOptionsValidator>.Instance;

    public AppLinksOptionsValidator()
        : this(new AppLinksSource(AppLinksOptions.SectionName))
    {
    }

    public ValidateOptionsResult Validate(string? name, AppLinksOptions options)
    {
        var failures = new List<string>();
        if (options.CacheDuration < TimeSpan.Zero)
        {
            failures.Add($"{Key("CacheDuration")} must not be negative.");
        }

        var packages = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < options.Android.Count; i++)
        {
            CheckAndroid(options.Android[i], Entry("Android", i), options.SkipIncompleteApps, packages, failures);
        }

        var appIds = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < options.Apple.Count; i++)
        {
            CheckApple(options.Apple[i], Entry("Apple", i), options.SkipIncompleteApps, appIds, failures);
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private string Key(string property) => source.SectionPath is null ? property : ConfigurationKey(property);

    private string Entry(string platform, int index) =>
        source.SectionPath is null ? $"{platform}[{index}]" : ConfigurationKey($"{platform}:{index}");

    private string ConfigurationKey(string key) => source.SectionPath is "" ? key : $"{source.SectionPath}:{key}";

    private string Member(string entry, string property) => source.SectionPath is null ? $"{entry}.{property}" : $"{entry}:{property}";

    private void CheckAndroid(AndroidAppLink app, string at, bool skipIncomplete, HashSet<string> seen, List<string> failures)
    {
        var named = PackageName().IsMatch(app.PackageName);
        var who = named ? $" (Android app {app.PackageName})" : string.Empty;
        if (!string.IsNullOrWhiteSpace(app.PackageName) || !skipIncomplete)
        {
            if (!named)
            {
                failures.Add($"{Member(at, "PackageName")} '{app.PackageName}' is not an Android package name such as com.example.app.");
            }
            else if (AppLinkCompleteness.IsComplete(app) && !seen.Add(app.PackageName))
            {
                failures.Add($"{Member(at, "PackageName")} '{app.PackageName}' is listed twice.");
            }
        }

        if (!AppLinkCompleteness.IsComplete(app) && skipIncomplete)
        {
            LogSkipped(logger, $"{at}{who}", "it has no package name or no fingerprint yet");
        }
        else if (app.Sha256CertFingerprints.Count == 0)
        {
            failures.Add($"{Member(at, "Sha256CertFingerprints")} needs at least one fingerprint{who}.");
        }

        failures.AddRange(app.Sha256CertFingerprints
            .Where(fingerprint => !Fingerprint().IsMatch(fingerprint))
            .Select(fingerprint => $"{Member(at, "Sha256CertFingerprints")} '{fingerprint}' is not a SHA-256 fingerprint (32 hex pairs separated by colons){who}."));
        failures.AddRange(app.Relations
            .Where(relation => !relation.StartsWith("delegate_permission/", StringComparison.Ordinal))
            .Select(relation => $"{Member(at, "Relations")} '{relation}' is not a Digital Asset Links relation such as {AndroidRelations.HandleAllUrls}{who}."));
    }

    private void CheckApple(AppleAppLink app, string at, bool skipIncomplete, HashSet<string> seen, List<string> failures)
    {
        var named = AppId().IsMatch(app.AppId);
        var who = named ? $" (Apple app {app.AppId})" : string.Empty;
        if (!AppLinkCompleteness.IsComplete(app) && skipIncomplete)
        {
            LogSkipped(logger, at, "it has no app id yet");
        }
        else if (!named)
        {
            failures.Add($"{Member(at, "AppId")} '{app.AppId}' is not a team id and bundle id such as ABCDE12345.com.example.app.");
        }
        else if (!seen.Add(app.AppId))
        {
            failures.Add($"{Member(at, "AppId")} '{app.AppId}' is listed twice.");
        }

        if (!app.UniversalLinks && !app.WebCredentials)
        {
            failures.Add($"{at}{who} turns off both UniversalLinks and WebCredentials, so it would not be served.");
        }

        failures.AddRange(app.Paths.Concat(app.ExcludedPaths)
            .Where(path => !path.StartsWith('/'))
            .Select(path => $"{at}{who} path '{path}' must start with '/'."));
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "App link {Entry} is left out of the served files because {Reason}.")]
    private static partial void LogSkipped(ILogger logger, string entry, string reason);

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+$")]
    private static partial Regex PackageName();

    [GeneratedRegex("^([0-9A-Fa-f]{2}:){31}[0-9A-Fa-f]{2}$")]
    private static partial Regex Fingerprint();

    [GeneratedRegex(@"^[A-Z0-9]{10}\.[A-Za-z0-9.\-]+$")]
    private static partial Regex AppId();
}

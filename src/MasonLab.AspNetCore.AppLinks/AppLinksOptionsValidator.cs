using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace MasonLab.AspNetCore.AppLinks;

/// <summary>
/// Refuses a configuration that Android or Apple would ignore without a word: a malformed package name, fingerprint,
/// app id or path, or an app listed twice. Runs at startup.
/// </summary>
internal sealed partial class AppLinksOptionsValidator : IValidateOptions<AppLinksOptions>
{
    public ValidateOptionsResult Validate(string? name, AppLinksOptions options)
    {
        var failures = new List<string>();
        if (options.CacheDuration < TimeSpan.Zero)
        {
            failures.Add("AppLinks:CacheDuration must not be negative.");
        }

        var packages = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < options.Android.Count; i++)
        {
            CheckAndroid(options.Android[i], $"AppLinks:Android:{i}", packages, failures);
        }

        var appIds = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < options.Apple.Count; i++)
        {
            CheckApple(options.Apple[i], $"AppLinks:Apple:{i}", appIds, failures);
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static void CheckAndroid(AndroidAppLink app, string at, HashSet<string> seen, List<string> failures)
    {
        if (!PackageName().IsMatch(app.PackageName))
        {
            failures.Add($"{at}:PackageName '{app.PackageName}' is not an Android package name such as com.example.app.");
        }
        else if (!seen.Add(app.PackageName))
        {
            failures.Add($"{at}:PackageName '{app.PackageName}' is listed twice.");
        }

        if (app.Sha256CertFingerprints.Count == 0)
        {
            failures.Add($"{at}:Sha256CertFingerprints needs at least one fingerprint.");
        }

        failures.AddRange(app.Sha256CertFingerprints
            .Where(fingerprint => !Fingerprint().IsMatch(fingerprint))
            .Select(fingerprint => $"{at}:Sha256CertFingerprints '{fingerprint}' is not a SHA-256 fingerprint (32 hex pairs separated by colons)."));
        failures.AddRange(app.Relations
            .Where(relation => !relation.StartsWith("delegate_permission/", StringComparison.Ordinal))
            .Select(relation => $"{at}:Relations '{relation}' is not a Digital Asset Links relation such as {AndroidRelations.HandleAllUrls}."));
    }

    private static void CheckApple(AppleAppLink app, string at, HashSet<string> seen, List<string> failures)
    {
        if (!AppId().IsMatch(app.AppId))
        {
            failures.Add($"{at}:AppId '{app.AppId}' is not a team id and bundle id such as ABCDE12345.com.example.app.");
        }
        else if (!seen.Add(app.AppId))
        {
            failures.Add($"{at}:AppId '{app.AppId}' is listed twice.");
        }

        if (!app.UniversalLinks && !app.WebCredentials)
        {
            failures.Add($"{at} turns off both UniversalLinks and WebCredentials, so it would not be served.");
        }

        failures.AddRange(app.Paths.Concat(app.ExcludedPaths)
            .Where(path => !path.StartsWith('/'))
            .Select(path => $"{at} path '{path}' must start with '/'."));
    }

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+$")]
    private static partial Regex PackageName();

    [GeneratedRegex("^([0-9A-Fa-f]{2}:){31}[0-9A-Fa-f]{2}$")]
    private static partial Regex Fingerprint();

    [GeneratedRegex(@"^[A-Z0-9]{10}\.[A-Za-z0-9.\-]+$")]
    private static partial Regex AppId();
}

namespace MasonLab.AspNetCore.AppLinks;

/// <summary>Tells an entry still being set up (a required part left empty) from one that is ready to serve.</summary>
internal static class AppLinkCompleteness
{
    public static bool IsComplete(AndroidAppLink app) =>
        !string.IsNullOrWhiteSpace(app.PackageName) && app.Sha256CertFingerprints.Count > 0;

    public static bool IsComplete(AppleAppLink app) => !string.IsNullOrWhiteSpace(app.AppId);

    public static IEnumerable<AndroidAppLink> Served(AppLinksOptions options) =>
        options.SkipIncompleteApps ? options.Android.Where(IsComplete) : options.Android;

    public static IEnumerable<AppleAppLink> ServedApple(AppLinksOptions options) =>
        options.SkipIncompleteApps ? options.Apple.Where(IsComplete) : options.Apple;
}

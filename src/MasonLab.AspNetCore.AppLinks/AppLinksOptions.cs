namespace MasonLab.AspNetCore.AppLinks;

/// <summary>
/// The apps this site is associated with. Bind it from configuration (section <c>AppLinks</c> by convention) or set it in
/// code; a platform with no app answers 404.
/// </summary>
public sealed class AppLinksOptions
{
    /// <summary>The default configuration section name.</summary>
    public const string SectionName = "AppLinks";

    /// <summary>The Android apps served in <c>/.well-known/assetlinks.json</c>.</summary>
    public IList<AndroidAppLink> Android { get; } = [];

    /// <summary>The iOS, iPadOS and macOS apps served in <c>/.well-known/apple-app-site-association</c>.</summary>
    public IList<AppleAppLink> Apple { get; } = [];

    /// <summary>
    /// How long clients and proxies may cache the files (<c>Cache-Control: public, max-age</c>). One hour by default;
    /// zero sends <c>no-cache</c>.
    /// </summary>
    public TimeSpan CacheDuration { get; set; } = TimeSpan.FromHours(1);
}

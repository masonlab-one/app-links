namespace MasonLab.AspNetCore.AppLinks;

/// <summary>One Apple app allowed to open this site's links, or to share its sign-in credentials.</summary>
public sealed class AppleAppLink
{
    /// <summary>The app identifier: the ten-character team id, a dot and the bundle id (<c>ABCDE12345.com.example.app</c>).</summary>
    public string AppId { get; set; } = string.Empty;

    /// <summary>
    /// The paths the app opens as universal links, such as <c>/orders/*</c>. Empty means every path. A path starts with
    /// <c>/</c> and may use <c>*</c> and <c>?</c> wildcards.
    /// </summary>
    public IList<string> Paths { get; } = [];

    /// <summary>Paths the app must not open, checked before <see cref="Paths"/>.</summary>
    public IList<string> ExcludedPaths { get; } = [];

    /// <summary>Whether the app opens this site's links (universal links). True by default.</summary>
    public bool UniversalLinks { get; set; } = true;

    /// <summary>Whether the app shares this site's saved passwords and passkeys (shared web credentials).</summary>
    public bool WebCredentials { get; set; }
}

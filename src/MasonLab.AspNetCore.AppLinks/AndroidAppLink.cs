namespace MasonLab.AspNetCore.AppLinks;

/// <summary>One Android app allowed to open this site's links, or to share its sign-in credentials.</summary>
public sealed class AndroidAppLink
{
    /// <summary>The app's package name, such as <c>com.example.app</c>.</summary>
    public string PackageName { get; set; } = string.Empty;

    /// <summary>
    /// The SHA-256 fingerprints of the app's signing certificates, as 32 colon-separated hex pairs. List the Play app
    /// signing key and, while testing, the upload or debug key. Lower case is accepted and served upper case.
    /// </summary>
    public IList<string> Sha256CertFingerprints { get; } = [];

    /// <summary>
    /// The relations granted. Empty means <see cref="AndroidRelations.HandleAllUrls"/>; add
    /// <see cref="AndroidRelations.GetLoginCredentials"/> to share passwords and passkeys with the app.
    /// </summary>
    public IList<string> Relations { get; } = [];
}

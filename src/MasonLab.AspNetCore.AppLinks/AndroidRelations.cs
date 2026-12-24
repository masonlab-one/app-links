namespace MasonLab.AspNetCore.AppLinks;

/// <summary>The Digital Asset Links relations an Android app can be granted.</summary>
public static class AndroidRelations
{
    /// <summary>The app may open this site's links (Android App Links).</summary>
    public const string HandleAllUrls = "delegate_permission/common.handle_all_urls";

    /// <summary>The app shares this site's saved passwords and passkeys (Credential Manager).</summary>
    public const string GetLoginCredentials = "delegate_permission/common.get_login_creds";
}

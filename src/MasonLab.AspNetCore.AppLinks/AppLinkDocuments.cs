using System.Text.Json;

namespace MasonLab.AspNetCore.AppLinks;

/// <summary>The two association files, written once from the options as UTF-8 JSON.</summary>
internal sealed class AppLinkDocuments
{
    public AppLinkDocuments(AppLinksOptions options)
    {
        var android = AppLinkCompleteness.Served(options).ToList();
        AssetLinks = android.Count == 0 ? null : WriteAssetLinks(android);
        var apple = AppLinkCompleteness.ServedApple(options).Where(app => app.UniversalLinks || app.WebCredentials).ToList();
        AppleAppSiteAssociation = apple.Count == 0 ? null : WriteAppleAppSiteAssociation(apple);
        CacheControl = options.CacheDuration <= TimeSpan.Zero
            ? "no-cache"
            : $"public, max-age={(long)options.CacheDuration.TotalSeconds}";
    }

    /// <summary>The Android file, or null when no Android app is configured.</summary>
    public byte[]? AssetLinks { get; }

    /// <summary>The Apple file, or null when no Apple app is configured.</summary>
    public byte[]? AppleAppSiteAssociation { get; }

    /// <summary>The <c>Cache-Control</c> value for both files.</summary>
    public string CacheControl { get; }

    private static byte[] WriteAssetLinks(IEnumerable<AndroidAppLink> apps)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartArray();
            foreach (var app in apps)
            {
                json.WriteStartObject();
                json.WriteStartArray("relation");
                foreach (var relation in app.Relations.Count == 0 ? [AndroidRelations.HandleAllUrls] : app.Relations.Distinct(StringComparer.Ordinal))
                {
                    json.WriteStringValue(relation);
                }

                json.WriteEndArray();
                json.WriteStartObject("target");
                json.WriteString("namespace", "android_app");
                json.WriteString("package_name", app.PackageName);
                json.WriteStartArray("sha256_cert_fingerprints");
                foreach (var fingerprint in app.Sha256CertFingerprints.Select(f => f.ToUpperInvariant()).Distinct(StringComparer.Ordinal))
                {
                    json.WriteStringValue(fingerprint);
                }

                json.WriteEndArray();
                json.WriteEndObject();
                json.WriteEndObject();
            }

            json.WriteEndArray();
        }

        return buffer.ToArray();
    }

    private static byte[] WriteAppleAppSiteAssociation(List<AppleAppLink> apps)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartObject();
            var linked = apps.Where(app => app.UniversalLinks).ToList();
            if (linked.Count > 0)
            {
                json.WriteStartObject("applinks");
                json.WriteStartArray("details");
                foreach (var app in linked)
                {
                    json.WriteStartObject();
                    json.WriteStartArray("appIDs");
                    json.WriteStringValue(app.AppId);
                    json.WriteEndArray();
                    json.WriteStartArray("components");
                    foreach (var path in app.ExcludedPaths)
                    {
                        json.WriteStartObject();
                        json.WriteString("/", path);
                        json.WriteBoolean("exclude", true);
                        json.WriteEndObject();
                    }

                    foreach (var path in app.Paths.Count == 0 ? ["*"] : app.Paths)
                    {
                        json.WriteStartObject();
                        json.WriteString("/", path);
                        json.WriteEndObject();
                    }

                    json.WriteEndArray();
                    json.WriteEndObject();
                }

                json.WriteEndArray();
                json.WriteEndObject();
            }

            var sharing = apps.Where(app => app.WebCredentials).ToList();
            if (sharing.Count > 0)
            {
                json.WriteStartObject("webcredentials");
                json.WriteStartArray("apps");
                foreach (var app in sharing)
                {
                    json.WriteStringValue(app.AppId);
                }

                json.WriteEndArray();
                json.WriteEndObject();
            }

            json.WriteEndObject();
        }

        return buffer.ToArray();
    }
}

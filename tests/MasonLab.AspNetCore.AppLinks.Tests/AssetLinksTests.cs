using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;

namespace MasonLab.AspNetCore.AppLinks.Tests;

public sealed class AssetLinksTests
{
    [Fact]
    public async Task Serves_each_android_app_from_settings_with_its_fingerprints_in_upper_case()
    {
        await using var app = await TestSite.StartAsync(new Dictionary<string, string?>
        {
            ["AppLinks:Android:0:PackageName"] = "com.example.app",
            ["AppLinks:Android:0:Sha256CertFingerprints:0"] = TestSite.Fingerprint.ToLowerInvariant(),
            ["AppLinks:Android:1:PackageName"] = "com.example.admin",
            ["AppLinks:Android:1:Sha256CertFingerprints:0"] = TestSite.Fingerprint,
            ["AppLinks:Android:1:Relations:0"] = AndroidRelations.HandleAllUrls,
            ["AppLinks:Android:1:Relations:1"] = AndroidRelations.GetLoginCredentials,
        });

        using var response = await app.GetTestClient().GetAsync(new Uri("/.well-known/assetlinks.json", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("public, max-age=3600", response.Headers.CacheControl?.ToString());
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var statements = json.RootElement.EnumerateArray().ToList();
        Assert.Equal(2, statements.Count);
        Assert.Equal([AndroidRelations.HandleAllUrls], statements[0].GetProperty("relation").EnumerateArray().Select(r => r.GetString()));
        var target = statements[0].GetProperty("target");
        Assert.Equal("android_app", target.GetProperty("namespace").GetString());
        Assert.Equal("com.example.app", target.GetProperty("package_name").GetString());
        Assert.Equal([TestSite.Fingerprint], target.GetProperty("sha256_cert_fingerprints").EnumerateArray().Select(f => f.GetString()));
        Assert.Equal(
            [AndroidRelations.HandleAllUrls, AndroidRelations.GetLoginCredentials],
            statements[1].GetProperty("relation").EnumerateArray().Select(r => r.GetString()));
    }

    [Fact]
    public async Task Answers_404_when_no_android_app_is_set()
    {
        await using var app = await TestSite.StartAsync(options => options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.app" }));

        using var response = await app.GetTestClient().GetAsync(new Uri("/.well-known/assetlinks.json", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Answers_head_with_the_headers_and_no_body()
    {
        await using var app = await TestSite.StartAsync(options =>
        {
            var android = new AndroidAppLink { PackageName = "com.example.app" };
            android.Sha256CertFingerprints.Add(TestSite.Fingerprint);
            options.Android.Add(android);
            options.CacheDuration = TimeSpan.Zero;
        });
        using var request = new HttpRequestMessage(HttpMethod.Head, "/.well-known/assetlinks.json");

        using var response = await app.GetTestClient().SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-cache", response.Headers.CacheControl?.ToString());
        Assert.Empty(await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
    }
}

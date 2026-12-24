using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;

namespace MasonLab.AspNetCore.AppLinks.Tests;

public sealed class AppleAppSiteAssociationTests
{
    private static readonly Uri Path = new("/.well-known/apple-app-site-association", UriKind.Relative);

    [Fact]
    public async Task Lists_excluded_paths_before_the_paths_each_app_opens()
    {
        await using var app = await TestSite.StartAsync(new Dictionary<string, string?>
        {
            ["AppLinks:Apple:0:AppId"] = "ABCDE12345.com.example.app",
            ["AppLinks:Apple:0:Paths:0"] = "/orders/*",
            ["AppLinks:Apple:0:ExcludedPaths:0"] = "/orders/export/*",
            ["AppLinks:Apple:0:WebCredentials"] = "true",
        });

        using var response = await app.GetTestClient().GetAsync(Path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var detail = json.RootElement.GetProperty("applinks").GetProperty("details")[0];
        Assert.Equal("ABCDE12345.com.example.app", detail.GetProperty("appIDs")[0].GetString());
        var components = detail.GetProperty("components").EnumerateArray().ToList();
        Assert.Equal("/orders/export/*", components[0].GetProperty("/").GetString());
        Assert.True(components[0].GetProperty("exclude").GetBoolean());
        Assert.Equal("/orders/*", components[1].GetProperty("/").GetString());
        Assert.False(components[1].TryGetProperty("exclude", out _));
        Assert.Equal("ABCDE12345.com.example.app", json.RootElement.GetProperty("webcredentials").GetProperty("apps")[0].GetString());
    }

    [Fact]
    public async Task Opens_every_path_when_none_is_listed_and_leaves_out_credentials_when_not_shared()
    {
        await using var app = await TestSite.StartAsync(options => options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.app" }));

        using var response = await app.GetTestClient().GetAsync(Path, TestContext.Current.CancellationToken);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var component = json.RootElement.GetProperty("applinks").GetProperty("details")[0].GetProperty("components")[0];
        Assert.Equal("*", component.GetProperty("/").GetString());
        Assert.False(json.RootElement.TryGetProperty("webcredentials", out _));
    }

    [Fact]
    public async Task Serves_only_credentials_for_an_app_without_universal_links()
    {
        await using var app = await TestSite.StartAsync(options => options.Apple.Add(
            new AppleAppLink { AppId = "ABCDE12345.com.example.app", UniversalLinks = false, WebCredentials = true }));

        using var response = await app.GetTestClient().GetAsync(Path, TestContext.Current.CancellationToken);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.False(json.RootElement.TryGetProperty("applinks", out _));
        Assert.Equal("ABCDE12345.com.example.app", json.RootElement.GetProperty("webcredentials").GetProperty("apps")[0].GetString());
    }

    [Fact]
    public async Task Answers_404_when_no_apple_app_is_set()
    {
        await using var app = await TestSite.StartAsync(_ => { });

        using var response = await app.GetTestClient().GetAsync(Path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

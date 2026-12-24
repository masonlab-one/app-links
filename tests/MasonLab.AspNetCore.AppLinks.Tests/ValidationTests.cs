using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MasonLab.AspNetCore.AppLinks.Tests;

public sealed class ValidationTests
{
    [Fact]
    public async Task Refuses_to_start_with_a_malformed_fingerprint_package_name_and_app_id()
    {
        var failure = await Assert.ThrowsAsync<OptionsValidationException>(() => TestSite.StartAsync(new Dictionary<string, string?>
        {
            ["AppLinks:Android:0:PackageName"] = "example",
            ["AppLinks:Android:0:Sha256CertFingerprints:0"] = "14:6D:E9",
            ["AppLinks:Apple:0:AppId"] = "com.example.app",
        }));

        Assert.Contains(failure.Failures, f => f.Contains("AppLinks:Android:0:PackageName", StringComparison.Ordinal));
        Assert.Contains(failure.Failures, f => f.Contains("Sha256CertFingerprints '14:6D:E9'", StringComparison.Ordinal));
        Assert.Contains(failure.Failures, f => f.Contains("AppLinks:Apple:0:AppId", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_an_app_listed_twice_a_path_without_a_slash_and_an_app_with_nothing_to_serve()
    {
        var options = new AppLinksOptions();
        options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.app" });
        var twice = new AppleAppLink { AppId = "ABCDE12345.com.example.app" };
        twice.Paths.Add("orders/*");
        options.Apple.Add(twice);
        options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.admin", UniversalLinks = false });
        var android = new AndroidAppLink { PackageName = "com.example.app" };
        options.Android.Add(android);

        var result = new AppLinksOptionsValidator().Validate(null, options);

        Assert.True(result.Failed);
        var failures = result.Failures!.ToList();
        Assert.Contains(failures, f => f.Contains("listed twice", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.Contains("'orders/*' must start with '/'", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.Contains("turns off both", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.Contains("needs at least one fingerprint", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Names_the_section_the_options_were_bound_from_and_the_app_by_its_package_name()
    {
        var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateSlimBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Mobile:Links:Android:0:PackageName"] = "com.example.app",
        });
        builder.Services.AddAppLinks(builder.Configuration.GetSection("Mobile:Links"));
        await using var app = builder.Build();

        var failure = Assert.Throws<OptionsValidationException>(() => app.Services.GetRequiredService<IOptions<AppLinksOptions>>().Value);

        Assert.Equal(
            "Mobile:Links:Android:0:Sha256CertFingerprints needs at least one fingerprint (Android app com.example.app).",
            Assert.Single(failure.Failures));
    }

    [Fact]
    public async Task Options_set_in_code_are_named_by_list_position_not_a_configuration_key()
    {
        var failure = await Assert.ThrowsAsync<OptionsValidationException>(() => TestSite.StartAsync(options =>
        {
            options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.app", UniversalLinks = false, WebCredentials = false });
            options.CacheDuration = TimeSpan.FromSeconds(-1);
        }));

        Assert.Contains("Apple[0] (Apple app ABCDE12345.com.example.app) turns off both UniversalLinks and WebCredentials, so it would not be served.", failure.Failures);
        Assert.Contains("CacheDuration must not be negative.", failure.Failures);
    }

    [Fact]
    public async Task Skipping_incomplete_apps_serves_the_complete_ones_and_still_refuses_malformed_values()
    {
        await using var app = await TestSite.StartAsync(new Dictionary<string, string?>
        {
            ["AppLinks:SkipIncompleteApps"] = "true",
            ["AppLinks:Android:0:PackageName"] = "com.example.app",
            ["AppLinks:Android:1:PackageName"] = "com.example.admin",
            ["AppLinks:Android:1:Sha256CertFingerprints:0"] = TestSite.Fingerprint,
            ["AppLinks:Apple:0:AppId"] = string.Empty,
        });
        using var client = app.GetTestClient();

        var assetLinks = await client.GetStringAsync(Microsoft.AspNetCore.Builder.AppLinksEndpointRouteBuilderExtensions.AssetLinksPath, TestContext.Current.CancellationToken);
        var apple = await client.GetAsync(Microsoft.AspNetCore.Builder.AppLinksEndpointRouteBuilderExtensions.AppleAppSiteAssociationPath, TestContext.Current.CancellationToken);

        Assert.Contains("com.example.admin", assetLinks, StringComparison.Ordinal);
        Assert.DoesNotContain("\"com.example.app\"", assetLinks, StringComparison.Ordinal);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, apple.StatusCode);

        var malformed = await Assert.ThrowsAsync<OptionsValidationException>(() => TestSite.StartAsync(new Dictionary<string, string?>
        {
            ["AppLinks:SkipIncompleteApps"] = "true",
            ["AppLinks:Android:0:PackageName"] = "example",
        }));
        Assert.Contains(malformed.Failures, f => f.StartsWith("AppLinks:Android:0:PackageName 'example'", StringComparison.Ordinal));
    }

    [Fact]
    public void Accepts_an_empty_configuration()
    {
        Assert.True(new AppLinksOptionsValidator().Validate(null, new AppLinksOptions()).Succeeded);
    }

    [Fact]
    public void Mapping_without_registering_says_what_to_call()
    {
        var app = Microsoft.AspNetCore.Builder.WebApplication.CreateSlimBuilder().Build();

        var failure = Assert.Throws<InvalidOperationException>(() => Microsoft.AspNetCore.Builder.AppLinksEndpointRouteBuilderExtensions.MapAppLinks(app));

        Assert.Contains("AddAppLinks", failure.Message, StringComparison.Ordinal);
    }
}

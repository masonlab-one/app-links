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

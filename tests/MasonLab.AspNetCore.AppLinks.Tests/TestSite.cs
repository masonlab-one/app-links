using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasonLab.AspNetCore.AppLinks.Tests;

/// <summary>A test server with the app-link files mapped, from settings or from code.</summary>
internal static class TestSite
{
    public const string Fingerprint = "14:6D:E9:83:C5:73:06:50:D8:EE:B9:95:2F:34:FC:64:16:A0:83:42:E6:1D:BE:A8:8A:04:96:B2:3F:CF:44:E5";

    public static async Task<WebApplication> StartAsync(Dictionary<string, string?> settings)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(settings);
        builder.Services.AddAppLinks(builder.Configuration.GetSection(AppLinksOptions.SectionName));
        var app = builder.Build();
        app.MapAppLinks();
        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }

    public static async Task<WebApplication> StartAsync(Action<AppLinksOptions> configure)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddAppLinks(configure);
        var app = builder.Build();
        app.MapAppLinks();
        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }
}

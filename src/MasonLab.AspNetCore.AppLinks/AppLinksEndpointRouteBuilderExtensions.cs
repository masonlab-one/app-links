using MasonLab.AspNetCore.AppLinks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.AspNetCore.Builder;

/// <summary>Maps the app-link files.</summary>
public static class AppLinksEndpointRouteBuilderExtensions
{
    /// <summary>The Android path.</summary>
    public const string AssetLinksPath = "/.well-known/assetlinks.json";

    /// <summary>The Apple path.</summary>
    public const string AppleAppSiteAssociationPath = "/.well-known/apple-app-site-association";

    /// <summary>
    /// Maps <c>GET</c> and <c>HEAD</c> for <c>/.well-known/assetlinks.json</c> and
    /// <c>/.well-known/apple-app-site-association</c>. Both allow anonymous callers, are left out of OpenAPI documents
    /// and answer 404 when their platform has no app. Call <c>AddAppLinks</c> first.
    /// </summary>
    public static IEndpointConventionBuilder MapAppLinks(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        if (endpoints.ServiceProvider.GetService<AppLinkDocuments>() is null)
        {
            throw new InvalidOperationException("Call services.AddAppLinks(...) before app.MapAppLinks().");
        }

        var group = endpoints.MapGroup(string.Empty);
        group.MapMethods(AssetLinksPath, [HttpMethods.Get, HttpMethods.Head], context =>
            Write(context, Documents(context).AssetLinks));
        group.MapMethods(AppleAppSiteAssociationPath, [HttpMethods.Get, HttpMethods.Head], context =>
            Write(context, Documents(context).AppleAppSiteAssociation));
        return group.AllowAnonymous().ExcludeFromDescription();
    }

    private static AppLinkDocuments Documents(HttpContext context) =>
        context.RequestServices.GetRequiredService<AppLinkDocuments>();

    private static Task Write(HttpContext context, byte[]? body)
    {
        if (body is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        }

        context.Response.ContentType = "application/json";
        context.Response.Headers.CacheControl = Documents(context).CacheControl;
        context.Response.ContentLength = body.Length;
        return HttpMethods.IsHead(context.Request.Method)
            ? Task.CompletedTask
            : context.Response.Body.WriteAsync(body, context.RequestAborted).AsTask();
    }
}

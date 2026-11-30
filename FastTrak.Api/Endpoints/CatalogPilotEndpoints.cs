using System.Security.Cryptography;
using Microsoft.Net.Http.Headers;

namespace FastTrak.Api.Endpoints;

internal static class CatalogPilotEndpoints
{
    public static void MapCatalogPilotEndpoints(this WebApplication app)
    {
        const string resourceName = "FastTrak.Api.Catalog.DunkinPilot.json";
        using var resource = typeof(CatalogPilotEndpoints).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("The embedded Dunkin catalog pilot is missing.");
        using var buffer = new MemoryStream();
        resource.CopyTo(buffer);
        var snapshot = buffer.ToArray();
        var entityTag = new EntityTagHeaderValue($"\"{Convert.ToHexString(SHA256.HashData(snapshot))}\"");

        app.MapGet("/api/v1/catalog/pilot/dunkin", (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-cache";
            return Results.File(snapshot, "application/json", entityTag: entityTag);
        })
        .WithTags("Catalog pilot")
        .WithSummary("Get the development Dunkin catalog snapshot");
    }
}

using FastTrak.Services;
using System.Text.Json;
using System.Security.Cryptography;
using Microsoft.Net.Http.Headers;

namespace FastTrak.Api.Endpoints;

internal static class CatalogPilotEndpoints
{
    public static void MapCatalogPilotEndpoints(this WebApplication app)
    {
        var entries = new List<object>();
        foreach (var restaurant in PilotRestaurant.Available)
        {
            var resourceName = $"FastTrak.Api.Catalog.{restaurant.Id}.pilot.json";
            using var resource = typeof(CatalogPilotEndpoints).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Missing catalog for {restaurant.Id}.");
            using var buffer = new MemoryStream();
            resource.CopyTo(buffer);
            var bytes = buffer.ToArray();
            using var document = JsonDocument.Parse(bytes);
            var root = document.RootElement;
            if (root.GetProperty("restaurantId").GetString() != restaurant.Id)
                throw new InvalidDataException($"Catalog identity mismatch for {restaurant.Id}.");
            entries.Add(new { id = restaurant.Id, name = restaurant.Name, path = restaurant.Route,
                version = root.GetProperty("catalogVersion").GetString(), items = root.GetProperty("items").GetArrayLength() });
            MapSnapshot(app, restaurant.Route, bytes);
        }
        MapSnapshot(app, "/api/v1/catalog/pilot", JsonSerializer.SerializeToUtf8Bytes(new { schemaVersion = 1, restaurants = entries }));
    }

    private static void MapSnapshot(WebApplication app, string route, byte[] snapshot)
    {
        var entityTag = new EntityTagHeaderValue($"\"{Convert.ToHexString(SHA256.HashData(snapshot))}\"");

        app.MapGet(route, (HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-cache";
            return Results.File(snapshot, "application/json", entityTag: entityTag);
        })
        .WithTags("Catalog pilot")
        .WithSummary("Get a development catalog resource");
    }
}

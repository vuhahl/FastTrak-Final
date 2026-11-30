#if DEBUG
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace FastTrak.Services;

internal sealed class CatalogPilotClient
{
    private const int MaxSnapshotBytes = 64 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        PropertyNameCaseInsensitive = false,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 12
    };
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false });
    private static readonly SemaphoreSlim RefreshLock = new(1);

    internal static async Task<PilotResult> RefreshAsync(PilotRestaurant restaurant)
    {
        await RefreshLock.WaitAsync();
        try
        {
            return await RefreshCoreAsync(restaurant);
        }
        finally
        {
            RefreshLock.Release();
        }
    }

    private static async Task<PilotResult> RefreshCoreAsync(PilotRestaurant restaurant)
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, restaurant.Id + "-pilot.json");
        byte[]? savedBytes = null;
        PilotSnapshot? saved = null;
        try
        {
            using var file = File.OpenRead(path);
            var bytes = await ReadBoundedAsync(file, CancellationToken.None);
            saved = Parse(bytes, restaurant.Id);
            savedBytes = bytes;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            // A missing or invalid cache can be replaced by the next valid response.
        }

#if ANDROID
        const string origin = "http://10.0.2.2:5050";
#else
        const string origin = "http://localhost:5050";
#endif
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        using var request = new HttpRequestMessage(HttpMethod.Get, origin + restaurant.Route);
        if (savedBytes is not null)
        {
            var digest = Convert.ToHexString(SHA256.HashData(savedBytes));
            request.Headers.IfNoneMatch.Add(new EntityTagHeaderValue($"\"{digest}\""));
        }

        try
        {
            using var response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            if (response.StatusCode == HttpStatusCode.NotModified && saved is not null)
                return new(saved, "Saved menu is up to date.");

            if (response.StatusCode != HttpStatusCode.OK ||
                response.Content.Headers.ContentType?.MediaType != "application/json")
                return Fallback(saved);

            using var stream = await response.Content.ReadAsStreamAsync(deadline.Token);
            var bytes = await ReadBoundedAsync(stream, deadline.Token);
            var snapshot = Parse(bytes, restaurant.Id);
            var pending = path + ".tmp";
            try
            {
                await File.WriteAllBytesAsync(pending, bytes, deadline.Token);
                File.Move(pending, path, overwrite: true);
            }
            finally
            {
                File.Delete(pending);
            }

            return new(snapshot, "Downloaded and saved a validated menu.");
        }
        catch (Exception error) when (error is HttpRequestException or IOException or UnauthorizedAccessException
                                      or JsonException or OperationCanceledException)
        {
            return Fallback(saved);
        }
    }

    private static PilotResult Fallback(PilotSnapshot? saved) => new(saved, saved is null
        ? "No validated menu available. Check the development API and try again."
        : "Refresh failed. Showing the last validated menu.");

    private static async Task<byte[]> ReadBoundedAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var bytes = new MemoryStream();
        var chunk = new byte[4096];
        int count;
        while ((count = await stream.ReadAsync(chunk.AsMemory(), cancellationToken)) != 0)
        {
            if (bytes.Length + count > MaxSnapshotBytes)
                throw new JsonException("The catalog is too large.");

            bytes.Write(chunk, 0, count);
        }

        return bytes.ToArray();
    }

    internal static PilotSnapshot Parse(byte[] bytes, string expectedId = "dunkin")
    {
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 12 });
        CheckDuplicateProperties(document.RootElement);
        var snapshot = document.RootElement.Deserialize<PilotSnapshot>(JsonOptions);
        if (snapshot is not { SchemaVersion: 1 or 2,  Market: "US",
                             Source: { } source, Items.Length: > 0 } ||
            snapshot.RestaurantId != expectedId || snapshot.CatalogVersion is not { } version ||
            !Regex.IsMatch(version, @"\A[0-9]{4}-[0-9]{2}-[0-9]{2}\.[1-9][0-9]*\z") ||
            !DateOnly.TryParseExact(version[..10], "yyyy-MM-dd", out var releaseDate) ||
            !Uri.TryCreate(source.Url, UriKind.Absolute, out var url) ||
            url.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(url.Host) || url.UserInfo.Length != 0 ||
            (snapshot.SchemaVersion == 1 && source.PublishedOn is null) || source.PublishedOn > source.ReviewedOn || source.ReviewedOn > releaseDate)
            throw new JsonException("Invalid pilot metadata.");

        var items = new Dictionary<string, PilotItem>(StringComparer.Ordinal);
        foreach (var item in snapshot.Items)
        {
            if (item is not { Id: { } id, Nutrition: { } nutrition } ||
                !Regex.IsMatch(id, @"\A[a-z0-9]+(?:-[a-z0-9]+)*\z") || !items.TryAdd(id, item) ||
                string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Serving) ||
                (snapshot.SchemaVersion == 1
                    ? item.SourcePage is not > 0 || item.SourceSection is not null || item.Availability is not ("permanent" or "limited-time")
                    : item.SourcePage is not null || string.IsNullOrWhiteSpace(item.SourceSection) || item.Availability != "listed") ||
                nutrition.CaloriesKcal < 0 || nutrition.ProteinGrams < 0 ||
                nutrition.CarbohydrateGrams < 0 || nutrition.FatGrams < 0 || nutrition.SodiumMilligrams < 0)
                throw new JsonException("Invalid pilot item.");
        }

        ValidateChoiceGroups(snapshot.ChoiceGroups, items);
        return snapshot;
    }

    private static void ValidateChoiceGroups(
        PilotChoiceGroup[]? groups, IReadOnlyDictionary<string, PilotItem> items)
    {
        if (groups is null)
            throw new JsonException("Choice groups must be an array.");

        var groupIds = new HashSet<string>(StringComparer.Ordinal);
        var assignedItems = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in groups)
        {
            if (group is not { Id: { } groupId, Options.Length: >= 2 } ||
                !Regex.IsMatch(groupId, @"\A[a-z0-9]+(?:-[a-z0-9]+)*\z") || !groupIds.Add(groupId) ||
                string.IsNullOrWhiteSpace(group.Name) || string.IsNullOrWhiteSpace(group.Label))
                throw new JsonException("Invalid catalog choice group.");

            var labels = new HashSet<string>(StringComparer.Ordinal);
            var servings = new HashSet<(string Size, string Availability)>();
            foreach (var option in group.Options)
            {
                if (option is not { ItemId: { } itemId, Label: { } label } ||
                    string.IsNullOrWhiteSpace(label) || !labels.Add(label) ||
                    !items.TryGetValue(itemId, out var item) || !assignedItems.Add(itemId))
                    throw new JsonException("Invalid catalog choice option.");

                servings.Add((item.Serving, item.Availability));
            }

            if (servings.Count != 1)
                throw new JsonException("Choice options must have the same serving and availability.");
        }
    }

    private static void CheckDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new JsonException("Duplicate catalog property.");

                CheckDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                CheckDuplicateProperties(item);
        }
    }
}

internal sealed record PilotResult(PilotSnapshot? Snapshot, string Status);

internal sealed class PilotSnapshot
{
    public required int SchemaVersion { get; init; }
    public required string CatalogVersion { get; init; }
    public required string RestaurantId { get; init; }
    public required string Market { get; init; }
    public required PilotSource Source { get; init; }
    public required PilotItem[] Items { get; init; }
    public PilotChoiceGroup[] ChoiceGroups { get; init; } = [];
}

internal sealed class PilotChoiceGroup
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required PilotChoiceOption[] Options { get; init; }
}

internal sealed class PilotChoiceOption
{
    public required string Label { get; init; }
    public required string ItemId { get; init; }
}

internal sealed class PilotSource
{
    public required string Url { get; init; }
    public required DateOnly? PublishedOn { get; init; }
    public required DateOnly ReviewedOn { get; init; }
}

internal sealed class PilotItem
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Serving { get; init; }
    public required string Availability { get; init; }
    public int? SourcePage { get; init; }
    public string? SourceSection { get; init; }
    public required PilotNutrition Nutrition { get; init; }
}

internal sealed class PilotNutrition
{
    public required decimal? CaloriesKcal { get; init; }
    public required decimal? ProteinGrams { get; init; }
    public required decimal? CarbohydrateGrams { get; init; }
    public required decimal? FatGrams { get; init; }
    public required decimal? SodiumMilligrams { get; init; }
}
#endif

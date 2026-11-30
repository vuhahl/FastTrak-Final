namespace FastTrak.Services;

internal sealed record PilotRestaurant(string Id, string Name)
{
    internal string Route => "/api/v1/catalog/pilot/" + Id;

    internal static readonly PilotRestaurant[] Available =
    [
        new("dunkin", "Dunkin'"),
        new("panda-express", "Panda Express")
    ];
}

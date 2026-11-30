#if DEBUG
using FastTrak.Services;

namespace FastTrak.Views;

internal sealed class CatalogPilotPage : ContentPage
{
    private readonly Label _status = new();
    private readonly Label _version = new();
    private readonly VerticalStackLayout _items = new() { Spacing = 12 };
    private readonly Button _refresh = new() { Text = "Refresh menu" };

    public CatalogPilotPage()
    {
        Title = "Dunkin' catalog preview";
        _refresh.Clicked += async (_, _) => await RefreshAsync();
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 12,
                Children = { _refresh, _status, _version, _items }
            }
        };
    }

    private async Task RefreshAsync()
    {
        _refresh.IsEnabled = false;
        _status.Text = "Checking the development catalog...";
        try
        {
            var result = await CatalogPilotClient.RefreshAsync();
            _status.Text = result.Status;
            _items.Children.Clear();
            _version.Text = "";
            if (result.Snapshot is not { } snapshot)
                return;

            _version.Text = $"Version {snapshot.CatalogVersion} | Reviewed {snapshot.Source.ReviewedOn:yyyy-MM-dd}";
            foreach (var item in snapshot.Items)
            {
                var nutrition = item.Nutrition;
                _items.Children.Add(new Label
                {
                    Text = $"{item.Name} ({item.Serving})\n{item.Availability}\n" +
                           $"Calories {Format(nutrition.CaloriesKcal, "kcal")} | Protein {Format(nutrition.ProteinGrams, "g")} | " +
                           $"Carbs {Format(nutrition.CarbohydrateGrams, "g")} | Fat {Format(nutrition.FatGrams, "g")} | " +
                           $"Sodium {Format(nutrition.SodiumMilligrams, "mg")}"
                });
            }
        }
        finally
        {
            _refresh.IsEnabled = true;
        }
    }

    private static string Format(decimal? value, string unit) =>
        value.HasValue ? $"{value.Value:G29} {unit}" : "unavailable";
}
#endif

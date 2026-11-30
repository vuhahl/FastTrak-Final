#if DEBUG
using FastTrak.Services;

namespace FastTrak.Views;

internal sealed class CatalogPilotPage : ContentPage
{
    private readonly Label _status = new();
    private readonly Label _version = new();
    private readonly VerticalStackLayout _items = new() { Spacing = 12 };
    private readonly Button _refresh = new() { Text = "Refresh menu" };
    private readonly Dictionary<string, string> _selections = new(StringComparer.Ordinal);

    private readonly PilotRestaurant _restaurant;

    public CatalogPilotPage(PilotRestaurant restaurant)
    {
        _restaurant = restaurant;
        Title = restaurant.Name + " catalog preview";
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
            var result = await CatalogPilotClient.RefreshAsync(_restaurant);
            _status.Text = result.Status;
            _items.Children.Clear();
            _version.Text = "";
            if (result.Snapshot is not { } snapshot)
                return;

            _version.Text = $"Version {snapshot.CatalogVersion} | Reviewed {snapshot.Source.ReviewedOn:yyyy-MM-dd}";
            var byId = snapshot.Items.ToDictionary(item => item.Id, StringComparer.Ordinal);
            var groupedIds = snapshot.ChoiceGroups.SelectMany(group => group.Options)
                .Select(option => option.ItemId).ToHashSet(StringComparer.Ordinal);
            foreach (var group in snapshot.ChoiceGroups)
                AddChoiceGroup(group, byId);
            foreach (var item in snapshot.Items.Where(item => !groupedIds.Contains(item.Id)))
                _items.Children.Add(new Label
                {
                    Text = $"{item.Name} ({item.Serving})\n{item.Availability}\n{NutritionText(item.Nutrition)}"
                });
        }
        finally
        {
            _refresh.IsEnabled = true;
        }
    }

    private void AddChoiceGroup(PilotChoiceGroup group, IReadOnlyDictionary<string, PilotItem> items)
    {
        var picker = new Picker
        {
            Title = group.Label,
            ItemsSource = group.Options.Select(option => option.Label).ToArray()
        };
        var values = new Label();
        picker.SelectedIndexChanged += (_, _) =>
        {
            if (picker.SelectedIndex < 0)
                return;

            var choice = group.Options[picker.SelectedIndex];
            _selections[group.Id] = choice.ItemId;
            values.Text = NutritionText(items[choice.ItemId].Nutrition);
        };

        _selections.TryGetValue(group.Id, out var savedChoice);
        var savedIndex = Array.FindIndex(group.Options, option => option.ItemId == savedChoice);
        picker.SelectedIndex = Math.Max(0, savedIndex);
        _items.Children.Add(new VerticalStackLayout
        {
            Spacing = 4,
            Children = { new Label { Text = group.Name }, new Label { Text = group.Label }, picker, values }
        });
    }

    private static string NutritionText(PilotNutrition nutrition) =>
        $"Calories {Format(nutrition.CaloriesKcal, "kcal")} | Protein {Format(nutrition.ProteinGrams, "g")} | " +
        $"Carbs {Format(nutrition.CarbohydrateGrams, "g")} | Fat {Format(nutrition.FatGrams, "g")} | " +
        $"Sodium {Format(nutrition.SodiumMilligrams, "mg")}";

    private static string Format(decimal? value, string unit) =>
        value.HasValue ? $"{value.Value:G29} {unit}" : "unavailable";
}
#endif

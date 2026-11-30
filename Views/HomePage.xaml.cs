namespace FastTrak.Views;
using FastTrak.ViewModels;

public partial class HomePage : ContentPage
{
	public HomePage(HomeViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
#if DEBUG
        var pilot = new ToolbarItem { Text = "Catalog preview" };
        pilot.Clicked += async (_, _) =>
        {
            var restaurants = FastTrak.Services.PilotRestaurant.Available;
            var name = await DisplayActionSheet("Choose a restaurant", "Cancel", null,
                restaurants.Select(entry => entry.Name).ToArray());
            var selected = restaurants.FirstOrDefault(entry => entry.Name == name);
            if (selected is not null)
                await Navigation.PushAsync(new CatalogPilotPage(selected));
        };
        ToolbarItems.Add(pilot);
#endif
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ((HomeViewModel)BindingContext).LoadAsync();
    }
}
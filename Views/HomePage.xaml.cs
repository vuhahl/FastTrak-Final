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
        pilot.Clicked += async (_, _) => await Navigation.PushAsync(new CatalogPilotPage());
        ToolbarItems.Add(pilot);
#endif
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ((HomeViewModel)BindingContext).LoadAsync();
    }
}
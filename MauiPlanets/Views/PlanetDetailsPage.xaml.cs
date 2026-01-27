using MauiPlanets.Models;

namespace MauiPlanets.Views;

public partial class PlanetDetailsPage : ContentPage
{
    public PlanetDetailsPage(Planet planet)
    {
        InitializeComponent();
        BindingContext = planet;
    }

    async void OnNasaClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Planet p) return;

        if (string.IsNullOrWhiteSpace(p.NasaUrl))
        {
            await DisplayAlert("No link", "NASA link is missing for this planet.", "OK");
            return;
        }

        await Launcher.Default.OpenAsync(p.NasaUrl);
    }

    async void BackButton_Clicked(object sender, EventArgs e)
        => await Navigation.PopAsync();
}
using MauiPlanets.Models;
using MauiPlanets.Services;

namespace MauiPlanets.Views;

public partial class PlanetsPage : ContentPage
{
	private const uint AnimationDuration = 800u;

	public PlanetsPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		var featured = PlanetsServices.GetFeaturedPlanets();
		var all = PlanetsServices.GetAllPlanets();

		System.Diagnostics.Debug.WriteLine($"FEATURED: {featured.Count}, ALL: {all.Count}");

		lstPopularPlanets.ItemsSource = featured;
		lstAllPlanets.ItemsSource = all;
	}

	async void Planets_SelectionChanged(System.Object sender, Microsoft.Maui.Controls.SelectionChangedEventArgs e)
	{
		await Navigation.PushAsync(new PlanetDetailsPage(e.CurrentSelection.First() as Planet));
	}

	async void ProfilePic_Cliked(System.Object sender, System.EventArgs e)
	{
		_ = MainContentGrid.TranslateTo(-this.Width * 0.5, this.Height * 0.1, AnimationDuration, Easing.CubicIn);
		await MainContentGrid.ScaleTo(0.8, AnimationDuration);
		_ = MainContentGrid.ScaleTo(0.8, AnimationDuration);
	}
}
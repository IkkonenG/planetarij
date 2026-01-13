using MauiPlanets.Views;

namespace MauiPlanets;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Регистрация маршрутов для навигации
        Routing.RegisterRoute(nameof(PlanetsPage), typeof(PlanetsPage));
        Routing.RegisterRoute(nameof(PlanetDetailsPage), typeof(PlanetDetailsPage));
    }
}
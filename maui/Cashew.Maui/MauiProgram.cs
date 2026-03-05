using Cashew.Maui.Services;
using Cashew.Maui.ViewModels;
using Cashew.Maui.Views;

namespace Cashew.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<IFinanceService, InMemoryFinanceService>();
        builder.Services.AddSingleton<AppShell>();

        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<TransactionsViewModel>();
        builder.Services.AddSingleton<BudgetsViewModel>();
        builder.Services.AddSingleton<GoalsViewModel>();

        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<TransactionsPage>();
        builder.Services.AddSingleton<BudgetsPage>();
        builder.Services.AddSingleton<GoalsPage>();

        return builder.Build();
    }
}

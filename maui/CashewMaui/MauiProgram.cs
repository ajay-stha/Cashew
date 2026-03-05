using CashewMaui.Services;
using CashewMaui.ViewModels;
using CashewMaui.Views;

namespace CashewMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"));

        builder.Services.AddSingleton<IFinanceRepository, FinanceRepository>();
        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<TransactionsViewModel>();
        builder.Services.AddSingleton<BudgetsViewModel>();
        builder.Services.AddSingleton<GoalsViewModel>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<TransactionsPage>();
        builder.Services.AddSingleton<BudgetsPage>();
        builder.Services.AddSingleton<GoalsPage>();

        return builder.Build();
    }
}

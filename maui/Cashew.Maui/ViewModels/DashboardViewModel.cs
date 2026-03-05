using CommunityToolkit.Mvvm.ComponentModel;
using Cashew.Maui.Services;

namespace Cashew.Maui.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly IFinanceService _financeService;

    [ObservableProperty] private decimal balance;
    [ObservableProperty] private int transactionCount;
    [ObservableProperty] private int budgetCount;
    [ObservableProperty] private int goalCount;

    public DashboardViewModel(IFinanceService financeService)
    {
        _financeService = financeService;
        Refresh();
    }

    public void Refresh()
    {
        Balance = _financeService.GetBalance();
        TransactionCount = _financeService.GetTransactions().Count;
        BudgetCount = _financeService.GetBudgets().Count;
        GoalCount = _financeService.GetGoals().Count;
    }
}

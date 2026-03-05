using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cashew.Maui.Models;
using Cashew.Maui.Services;

namespace Cashew.Maui.ViewModels;

public partial class BudgetsViewModel : BaseViewModel
{
    private readonly IFinanceService _financeService;

    public ObservableCollection<Budget> Budgets { get; } = [];

    [ObservableProperty] private string budgetName = string.Empty;
    [ObservableProperty] private decimal spendingLimit = 500;

    public BudgetsViewModel(IFinanceService financeService)
    {
        _financeService = financeService;
        Reload();
    }

    [RelayCommand]
    public void AddBudget()
    {
        _financeService.AddBudget(new Budget
        {
            Name = string.IsNullOrWhiteSpace(BudgetName) ? "New Budget" : BudgetName,
            SpendingLimit = SpendingLimit
        });
        BudgetName = string.Empty;
        SpendingLimit = 500;
        Reload();
    }

    private void Reload()
    {
        Budgets.Clear();
        foreach (var item in _financeService.GetBudgets())
            Budgets.Add(item);
    }
}

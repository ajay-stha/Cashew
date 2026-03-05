using System.Collections.ObjectModel;
using CashewMaui.Models;
using CashewMaui.Services;

namespace CashewMaui.ViewModels;

public sealed class BudgetsViewModel : BaseViewModel
{
    private readonly IFinanceRepository _repository;
    private string _name = string.Empty;
    private decimal _limit;

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public decimal Limit { get => _limit; set => SetProperty(ref _limit, value); }
    public ObservableCollection<Budget> Budgets { get; } = [];

    public RelayCommand AddBudgetCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public BudgetsViewModel(IFinanceRepository repository)
    {
        _repository = repository;
        AddBudgetCommand = new RelayCommand(AddBudgetAsync);
        RefreshCommand = new RelayCommand(LoadAsync);
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        var budgets = await _repository.GetBudgetsAsync();
        Budgets.Clear();
        foreach (var budget in budgets)
        {
            Budgets.Add(budget);
        }
    }

    private async Task AddBudgetAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || Limit <= 0) return;

        var start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        await _repository.AddBudgetAsync(new Budget(Guid.NewGuid(), Name, start, end, Limit, new Dictionary<string, decimal>()));

        Name = string.Empty;
        Limit = 0;
        await LoadAsync();
    }
}

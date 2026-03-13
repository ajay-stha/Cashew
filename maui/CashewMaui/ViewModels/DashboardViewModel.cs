using System.Collections.ObjectModel;
using CashewMaui.Models;
using CashewMaui.Services;

namespace CashewMaui.ViewModels;

public sealed class DashboardViewModel : BaseViewModel
{
    private readonly IFinanceRepository _repository;

    private decimal _monthIncome;
    private decimal _monthSpent;
    private decimal _monthNet;

    public decimal MonthIncome { get => _monthIncome; set => SetProperty(ref _monthIncome, value); }
    public decimal MonthSpent { get => _monthSpent; set => SetProperty(ref _monthSpent, value); }
    public decimal MonthNet { get => _monthNet; set => SetProperty(ref _monthNet, value); }

    public ObservableCollection<FinanceTransaction> RecentTransactions { get; } = [];

    public RelayCommand RefreshCommand { get; }

    public DashboardViewModel(IFinanceRepository repository)
    {
        _repository = repository;
        RefreshCommand = new RelayCommand(LoadAsync);
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        var now = DateTime.Now;
        MonthIncome = _repository.GetMonthlyIncome(now);
        MonthSpent = _repository.GetMonthlySpent(now);
        MonthNet = MonthIncome - MonthSpent;

        RecentTransactions.Clear();
        var transactions = await _repository.GetTransactionsAsync();
        foreach (var tx in transactions.Take(8))
        {
            RecentTransactions.Add(tx);
        }

        IsBusy = false;
    }
}

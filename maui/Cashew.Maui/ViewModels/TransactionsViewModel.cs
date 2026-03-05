using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cashew.Maui.Models;
using Cashew.Maui.Services;

namespace Cashew.Maui.ViewModels;

public partial class TransactionsViewModel : BaseViewModel
{
    private readonly IFinanceService _financeService;

    public ObservableCollection<TransactionRecord> Transactions { get; } = [];

    [ObservableProperty] private decimal amount;
    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string category = "Other";

    public TransactionsViewModel(IFinanceService financeService)
    {
        _financeService = financeService;
        Reload();
    }

    [RelayCommand]
    public void AddTransaction()
    {
        var value = Amount == 0 ? -1 : Amount;
        var record = new TransactionRecord
        {
            Amount = value,
            Title = string.IsNullOrWhiteSpace(Title) ? "Quick Add" : Title,
            Category = string.IsNullOrWhiteSpace(Category) ? "Other" : Category,
            Type = value >= 0 ? TransactionType.Income : TransactionType.Expense
        };

        _financeService.AddTransaction(record);
        Amount = 0;
        Title = string.Empty;
        Category = "Other";
        Reload();
    }

    [RelayCommand]
    public void ImportDeepLink(string deepLink)
    {
        if (string.IsNullOrWhiteSpace(deepLink)) return;
        _financeService.AddTransactionsFromDeepLink(deepLink);
        Reload();
    }

    private void Reload()
    {
        Transactions.Clear();
        foreach (var item in _financeService.GetTransactions())
            Transactions.Add(item);
    }
}

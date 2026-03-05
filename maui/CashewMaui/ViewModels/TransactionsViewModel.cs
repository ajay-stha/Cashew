using System.Collections.ObjectModel;
using CashewMaui.Models;
using CashewMaui.Services;

namespace CashewMaui.ViewModels;

public sealed class TransactionsViewModel : BaseViewModel
{
    private readonly IFinanceRepository _repository;
    private string _searchText = string.Empty;
    private decimal _amount;
    private string _title = string.Empty;
    private string _notes = string.Empty;
    private TransactionKind _selectedKind = TransactionKind.Expense;

    public ObservableCollection<FinanceTransaction> Transactions { get; } = [];

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _ = LoadAsync();
            }
        }
    }

    public decimal Amount { get => _amount; set => SetProperty(ref _amount, value); }
    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }
    public TransactionKind SelectedKind { get => _selectedKind; set => SetProperty(ref _selectedKind, value); }

    public Array Kinds => Enum.GetValues(typeof(TransactionKind));

    public RelayCommand AddTransactionCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public TransactionsViewModel(IFinanceRepository repository)
    {
        _repository = repository;
        AddTransactionCommand = new RelayCommand(AddTransactionAsync);
        RefreshCommand = new RelayCommand(LoadAsync);
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        var items = await _repository.GetTransactionsAsync(SearchText);
        Transactions.Clear();
        foreach (var item in items)
        {
            Transactions.Add(item);
        }
    }

    private async Task AddTransactionAsync()
    {
        if (string.IsNullOrWhiteSpace(Title)) return;

        var normalizedAmount = SelectedKind == TransactionKind.Expense ? -Math.Abs(Amount) : Amount;
        var tx = new FinanceTransaction(
            Guid.NewGuid(),
            DateTime.Now,
            normalizedAmount,
            Title,
            Notes,
            SelectedKind,
            "General",
            null,
            "Primary",
            SelectedKind is not TransactionKind.Upcoming and not TransactionKind.Subscription and not TransactionKind.Repeating,
            SelectedKind is TransactionKind.Subscription or TransactionKind.Repeating ? "monthly" : null);

        await _repository.AddTransactionAsync(tx);
        Title = string.Empty;
        Notes = string.Empty;
        Amount = 0;
        await LoadAsync();
    }
}

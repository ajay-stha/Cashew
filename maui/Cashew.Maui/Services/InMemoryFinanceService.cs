using System.Collections.ObjectModel;
using System.Text.Json;
using Cashew.Maui.Models;

namespace Cashew.Maui.Services;

public class InMemoryFinanceService : IFinanceService
{
    private readonly ObservableCollection<TransactionRecord> _transactions = [];
    private readonly ObservableCollection<Budget> _budgets = [];
    private readonly ObservableCollection<Goal> _goals = [];

    public InMemoryFinanceService()
    {
        Seed();
    }

    public IReadOnlyList<TransactionRecord> GetTransactions() => _transactions;
    public IReadOnlyList<Budget> GetBudgets() => _budgets;
    public IReadOnlyList<Goal> GetGoals() => _goals;

    public TransactionRecord AddTransaction(TransactionRecord transaction)
    {
        _transactions.Insert(0, transaction);
        return transaction;
    }

    public IEnumerable<TransactionRecord> AddTransactionsFromDeepLink(string deepLink)
    {
        var uri = new Uri(deepLink);
        var query = ParseQuery(uri.Query);
        var added = new List<TransactionRecord>();

        if (query.TryGetValue("JSON", out var jsonBlob) && !string.IsNullOrWhiteSpace(jsonBlob))
        {
            var payload = JsonSerializer.Deserialize<DeepLinkPayload>(jsonBlob);
            foreach (var item in payload?.Transactions ?? [])
            {
                added.Add(AddTransaction(Map(item)));
            }
            return added;
        }

        added.Add(AddTransaction(Map(new DeepLinkItem
        {
            Amount = query.GetValueOrDefault("amount"),
            Title = query.GetValueOrDefault("title"),
            Notes = query.GetValueOrDefault("notes"),
            Date = query.GetValueOrDefault("date"),
            Category = query.GetValueOrDefault("category"),
            Subcategory = query.GetValueOrDefault("subcategory"),
            Account = query.GetValueOrDefault("account")
        })));

        return added;
    }

    public Budget AddBudget(Budget budget)
    {
        _budgets.Add(budget);
        return budget;
    }

    public Goal AddGoal(Goal goal)
    {
        _goals.Add(goal);
        return goal;
    }

    public decimal GetBalance() => _transactions.Sum(x => x.Amount);

    public decimal GetBudgetSpent(Guid budgetId)
    {
        var budget = _budgets.FirstOrDefault(x => x.Id == budgetId);
        if (budget is null) return 0;

        return _transactions
            .Where(t => t.Date >= budget.StartDate && t.Date <= budget.EndDate && t.Amount < 0)
            .Sum(t => Math.Abs(t.Amount));
    }

    public decimal GetGoalProgress(Guid goalId)
    {
        var goal = _goals.FirstOrDefault(x => x.Id == goalId);
        if (goal is null || goal.TargetAmount <= 0) return 0;
        return Math.Clamp(goal.CurrentAmount / goal.TargetAmount, 0, 1);
    }

    private static Dictionary<string, string> ParseQuery(string query)
    {
        return query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('=', 2))
            .ToDictionary(
                p => Uri.UnescapeDataString(p[0]),
                p => p.Length > 1 ? Uri.UnescapeDataString(p[1]) : string.Empty,
                StringComparer.OrdinalIgnoreCase);
    }

    private static TransactionRecord Map(DeepLinkItem item)
    {
        decimal.TryParse(item.Amount, out var amount);
        DateTime.TryParse(item.Date, out var parsedDate);

        return new TransactionRecord
        {
            Amount = amount,
            Title = item.Title ?? "Transaction",
            Notes = item.Notes ?? string.Empty,
            Category = string.IsNullOrWhiteSpace(item.Subcategory) ? item.Category ?? "Other" : item.Subcategory,
            Subcategory = item.Subcategory,
            Account = item.Account ?? "Primary",
            Date = parsedDate == default ? DateTime.Now : parsedDate,
            Type = amount >= 0 ? TransactionType.Income : TransactionType.Expense
        };
    }

    private void Seed()
    {
        AddTransaction(new TransactionRecord { Amount = -45.22m, Title = "Groceries", Category = "Food" });
        AddTransaction(new TransactionRecord { Amount = 1400m, Title = "Salary", Category = "Income", Type = TransactionType.Income });
        AddBudget(new Budget { Name = "Monthly Budget", SpendingLimit = 1000 });
        AddGoal(new Goal { Name = "Emergency Fund", TargetAmount = 10000, CurrentAmount = 2100 });
    }

    private sealed class DeepLinkPayload
    {
        public List<DeepLinkItem> Transactions { get; set; } = [];
    }

    private sealed class DeepLinkItem
    {
        public string? Amount { get; set; }
        public string? Title { get; set; }
        public string? Notes { get; set; }
        public string? Date { get; set; }
        public string? Category { get; set; }
        public string? Subcategory { get; set; }
        public string? Account { get; set; }
    }
}

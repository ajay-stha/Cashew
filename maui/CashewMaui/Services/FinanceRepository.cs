using System.Text.Json;
using CashewMaui.Models;

namespace CashewMaui.Services;

public sealed class FinanceRepository : IFinanceRepository
{
    private readonly string _storePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private FinanceState _state = new();

    public FinanceRepository()
    {
        _storePath = Path.Combine(FileSystem.AppDataDirectory, "cashew-state.json");
        _state = LoadOrSeed();
    }

    public Task<FinanceState> GetStateAsync() => Task.FromResult(_state);

    public Task<IReadOnlyList<FinanceTransaction>> GetTransactionsAsync(string? search = null)
    {
        IEnumerable<FinanceTransaction> query = _state.Transactions.OrderByDescending(t => t.Date);
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (t.Notes ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase) ||
                t.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult<IReadOnlyList<FinanceTransaction>>(query.ToList());
    }

    public async Task AddTransactionAsync(FinanceTransaction transaction)
    {
        await _lock.WaitAsync();
        try
        {
            _state.Transactions.Add(transaction);
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task ToggleTransactionCompletionAsync(Guid transactionId, bool completed)
    {
        await _lock.WaitAsync();
        try
        {
            var index = _state.Transactions.FindIndex(t => t.Id == transactionId);
            if (index < 0) return;

            _state.Transactions[index] = _state.Transactions[index] with { Completed = completed };
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task<IReadOnlyList<Budget>> GetBudgetsAsync() => Task.FromResult<IReadOnlyList<Budget>>(_state.Budgets.ToList());

    public async Task AddBudgetAsync(Budget budget)
    {
        await _lock.WaitAsync();
        try
        {
            _state.Budgets.Add(budget);
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task<IReadOnlyList<Goal>> GetGoalsAsync() => Task.FromResult<IReadOnlyList<Goal>>(_state.Goals.ToList());

    public async Task AddGoalProgressAsync(Guid goalId, decimal amount)
    {
        await _lock.WaitAsync();
        try
        {
            var index = _state.Goals.FindIndex(g => g.Id == goalId);
            if (index < 0) return;

            var goal = _state.Goals[index];
            _state.Goals[index] = goal with { Progress = Math.Clamp(goal.Progress + amount, 0, goal.Target) };
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddGoalAsync(Goal goal)
    {
        await _lock.WaitAsync();
        try
        {
            _state.Goals.Add(goal);
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task<IReadOnlyList<Category>> GetCategoriesAsync() => Task.FromResult<IReadOnlyList<Category>>(_state.Categories.ToList());

    public async Task AddCategoryAsync(Category category)
    {
        await _lock.WaitAsync();
        try
        {
            _state.Categories.Add(category);
            await SaveAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task<string> ExportJsonAsync() => Task.FromResult(JsonSerializer.Serialize(_state, JsonOptions));

    public async Task ImportJsonAsync(string json)
    {
        var imported = JsonSerializer.Deserialize<FinanceState>(json, JsonOptions);
        if (imported is null) return;

        _state = imported;
        await SaveAsync();
    }

    public decimal GetMonthlySpent(DateTime month)
    {
        var tx = _state.Transactions.Where(t => t.Completed && t.Date.Year == month.Year && t.Date.Month == month.Month);
        return tx.Where(t => t.Amount < 0).Sum(t => Math.Abs(t.Amount));
    }

    public decimal GetMonthlyIncome(DateTime month)
    {
        var tx = _state.Transactions.Where(t => t.Completed && t.Date.Year == month.Year && t.Date.Month == month.Month);
        return tx.Where(t => t.Amount > 0).Sum(t => t.Amount);
    }

    private FinanceState LoadOrSeed()
    {
        if (File.Exists(_storePath))
        {
            var json = File.ReadAllText(_storePath);
            var loaded = JsonSerializer.Deserialize<FinanceState>(json, JsonOptions);
            if (loaded != null) return loaded;
        }

        return new FinanceState
        {
            Accounts =
            [
                new Account(Guid.NewGuid(), "Primary", 3200, true),
                new Account(Guid.NewGuid(), "Savings", 12000)
            ],
            Categories =
            [
                new Category(Guid.NewGuid(), "Shopping"),
                new Category(Guid.NewGuid(), "Groceries"),
                new Category(Guid.NewGuid(), "Salary", defaultForIncome: true)
            ],
            Budgets =
            [
                new Budget(Guid.NewGuid(), "Monthly Essentials", new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1), DateTime.Now.AddMonths(1).AddDays(-DateTime.Now.Day), 2200,
                    new Dictionary<string, decimal> { ["Groceries"] = 600, ["Shopping"] = 300 })
            ],
            Goals =
            [
                new Goal(Guid.NewGuid(), "Emergency fund", 5000, 1500, DateTime.Now.AddMonths(6))
            ],
            Transactions =
            [
                new FinanceTransaction(Guid.NewGuid(), DateTime.Now.AddDays(-2), -80, "Weekly groceries", "Local market", TransactionKind.Expense, "Groceries", null, "Primary"),
                new FinanceTransaction(Guid.NewGuid(), DateTime.Now.AddDays(-1), 2400, "Salary", "Monthly salary", TransactionKind.Income, "Salary", null, "Primary"),
                new FinanceTransaction(Guid.NewGuid(), DateTime.Now.AddDays(4), -12, "Streaming", "Video subscription", TransactionKind.Subscription, "Shopping", null, "Primary", false, "monthly")
            ]
        };
    }

    private async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(_state, JsonOptions);
        Directory.CreateDirectory(Path.GetDirectoryName(_storePath)!);
        await File.WriteAllTextAsync(_storePath, json);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}

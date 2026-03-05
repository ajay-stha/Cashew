namespace CashewMaui.Models;

public enum TransactionKind
{
    Expense,
    Income,
    Upcoming,
    Subscription,
    Repeating,
    Debt,
    Credit
}

public record Account(Guid Id, string Name, decimal Balance, bool IsPrimary = false);

public record Category(Guid Id, string Name, string? ParentCategory = null, bool DefaultForIncome = false);

public record Budget(Guid Id, string Name, DateTime StartDate, DateTime EndDate, decimal Limit, Dictionary<string, decimal> CategoryLimits);

public record Goal(Guid Id, string Name, decimal Target, decimal Progress, DateTime? DueDate = null);

public record FinanceTransaction(
    Guid Id,
    DateTime Date,
    decimal Amount,
    string Title,
    string Notes,
    TransactionKind Kind,
    string Category,
    string? Subcategory,
    string AccountName,
    bool Completed = true,
    string? RecurrenceRule = null);

public sealed class FinanceState
{
    public List<Account> Accounts { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Budget> Budgets { get; set; } = [];
    public List<Goal> Goals { get; set; } = [];
    public List<FinanceTransaction> Transactions { get; set; } = [];
}

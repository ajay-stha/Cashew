namespace Cashew.Maui.Models;

public class TransactionRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public decimal Amount { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Category { get; set; } = "Other";
    public string? Subcategory { get; set; }
    public string Account { get; set; } = "Primary";
    public DateTime Date { get; set; } = DateTime.Now;
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public bool Settled { get; set; } = true;
}

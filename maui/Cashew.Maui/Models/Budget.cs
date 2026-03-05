namespace Cashew.Maui.Models;

public class Budget
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal SpendingLimit { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);
    public Dictionary<string, decimal> CategoryLimits { get; set; } = [];
}

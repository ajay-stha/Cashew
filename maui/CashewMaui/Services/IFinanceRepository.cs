using CashewMaui.Models;

namespace CashewMaui.Services;

public interface IFinanceRepository
{
    Task<FinanceState> GetStateAsync();
    Task<IReadOnlyList<FinanceTransaction>> GetTransactionsAsync(string? search = null);
    Task AddTransactionAsync(FinanceTransaction transaction);
    Task ToggleTransactionCompletionAsync(Guid transactionId, bool completed);

    Task<IReadOnlyList<Budget>> GetBudgetsAsync();
    Task AddBudgetAsync(Budget budget);

    Task<IReadOnlyList<Goal>> GetGoalsAsync();
    Task AddGoalProgressAsync(Guid goalId, decimal amount);
    Task AddGoalAsync(Goal goal);

    Task<IReadOnlyList<Category>> GetCategoriesAsync();
    Task AddCategoryAsync(Category category);

    Task<string> ExportJsonAsync();
    Task ImportJsonAsync(string json);

    decimal GetMonthlySpent(DateTime month);
    decimal GetMonthlyIncome(DateTime month);
}

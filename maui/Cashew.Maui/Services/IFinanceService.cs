using Cashew.Maui.Models;

namespace Cashew.Maui.Services;

public interface IFinanceService
{
    IReadOnlyList<TransactionRecord> GetTransactions();
    IReadOnlyList<Budget> GetBudgets();
    IReadOnlyList<Goal> GetGoals();

    TransactionRecord AddTransaction(TransactionRecord transaction);
    IEnumerable<TransactionRecord> AddTransactionsFromDeepLink(string deepLink);

    Budget AddBudget(Budget budget);
    Goal AddGoal(Goal goal);

    decimal GetBalance();
    decimal GetBudgetSpent(Guid budgetId);
    decimal GetGoalProgress(Guid goalId);
}

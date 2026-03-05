using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cashew.Maui.Models;
using Cashew.Maui.Services;

namespace Cashew.Maui.ViewModels;

public partial class GoalsViewModel : BaseViewModel
{
    private readonly IFinanceService _financeService;

    public ObservableCollection<Goal> Goals { get; } = [];

    [ObservableProperty] private string goalName = string.Empty;
    [ObservableProperty] private decimal targetAmount = 1000;

    public GoalsViewModel(IFinanceService financeService)
    {
        _financeService = financeService;
        Reload();
    }

    [RelayCommand]
    public void AddGoal()
    {
        _financeService.AddGoal(new Goal
        {
            Name = string.IsNullOrWhiteSpace(GoalName) ? "New Goal" : GoalName,
            TargetAmount = TargetAmount,
            CurrentAmount = 0,
        });
        GoalName = string.Empty;
        TargetAmount = 1000;
        Reload();
    }

    private void Reload()
    {
        Goals.Clear();
        foreach (var item in _financeService.GetGoals())
            Goals.Add(item);
    }
}

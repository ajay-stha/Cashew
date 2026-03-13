using System.Collections.ObjectModel;
using CashewMaui.Models;
using CashewMaui.Services;

namespace CashewMaui.ViewModels;

public sealed class GoalsViewModel : BaseViewModel
{
    private readonly IFinanceRepository _repository;
    private string _name = string.Empty;
    private decimal _target;
    private decimal _progressToAdd = 100;
    private Goal? _selectedGoal;

    public ObservableCollection<Goal> Goals { get; } = [];

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public decimal Target { get => _target; set => SetProperty(ref _target, value); }
    public decimal ProgressToAdd { get => _progressToAdd; set => SetProperty(ref _progressToAdd, value); }
    public Goal? SelectedGoal { get => _selectedGoal; set => SetProperty(ref _selectedGoal, value); }

    public RelayCommand AddGoalCommand { get; }
    public RelayCommand AddProgressCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public GoalsViewModel(IFinanceRepository repository)
    {
        _repository = repository;
        AddGoalCommand = new RelayCommand(AddGoalAsync);
        AddProgressCommand = new RelayCommand(AddProgressAsync);
        RefreshCommand = new RelayCommand(LoadAsync);
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        var goals = await _repository.GetGoalsAsync();
        Goals.Clear();
        foreach (var goal in goals)
        {
            Goals.Add(goal);
        }
    }

    private async Task AddGoalAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || Target <= 0) return;

        await _repository.AddGoalAsync(new Goal(Guid.NewGuid(), Name, Target, 0, DateTime.Now.AddMonths(3)));
        Name = string.Empty;
        Target = 0;
        await LoadAsync();
    }

    private async Task AddProgressAsync()
    {
        if (SelectedGoal is null || ProgressToAdd <= 0) return;

        var goalId = SelectedGoal.Id;
        await _repository.AddGoalProgressAsync(goalId, ProgressToAdd);
        await LoadAsync();
        SelectedGoal = Goals.FirstOrDefault(g => g.Id == goalId);
    }
}

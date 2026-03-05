using CashewMaui.ViewModels;

namespace CashewMaui.Views;

public partial class GoalsPage : ContentPage
{
    public GoalsPage(GoalsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

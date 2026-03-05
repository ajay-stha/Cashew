using CashewMaui.ViewModels;

namespace CashewMaui.Views;

public partial class BudgetsPage : ContentPage
{
    public BudgetsPage(BudgetsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

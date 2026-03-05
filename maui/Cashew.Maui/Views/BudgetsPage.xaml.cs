using Cashew.Maui.ViewModels;

namespace Cashew.Maui.Views;

public partial class BudgetsPage : ContentPage
{
    public BudgetsPage(BudgetsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

using Cashew.Maui.ViewModels;

namespace Cashew.Maui.Views;

public partial class GoalsPage : ContentPage
{
    public GoalsPage(GoalsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

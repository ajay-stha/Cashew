using CommunityToolkit.Mvvm.ComponentModel;

namespace Cashew.Maui.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;
}

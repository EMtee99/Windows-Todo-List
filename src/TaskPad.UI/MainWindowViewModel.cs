using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskPad.UI;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "TaskPad";
}

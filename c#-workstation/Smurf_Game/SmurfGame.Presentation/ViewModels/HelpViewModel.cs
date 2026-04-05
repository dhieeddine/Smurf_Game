namespace SmurfGame.Presentation.ViewModels;

public class HelpViewModel : ViewModelBase
{
    public RelayCommand BackCommand { get; }

    public HelpViewModel(Action onBack)
    {
        BackCommand = new RelayCommand(onBack);
    }
}

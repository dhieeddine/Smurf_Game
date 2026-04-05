namespace SmurfGame.Presentation.ViewModels;

public class HomeViewModel : ViewModelBase
{
    public RelayCommand NewGameCommand { get; }

    public RelayCommand ContinueCommand { get; }

    public RelayCommand HelpCommand { get; }

    public RelayCommand QuitCommand { get; }

    public HomeViewModel(Action onNewGame, Action onContinue, Action onHelp, Action onQuit)
    {
        NewGameCommand = new RelayCommand(onNewGame);
        ContinueCommand = new RelayCommand(onContinue);
        HelpCommand = new RelayCommand(onHelp);
        QuitCommand = new RelayCommand(onQuit);
    }
}

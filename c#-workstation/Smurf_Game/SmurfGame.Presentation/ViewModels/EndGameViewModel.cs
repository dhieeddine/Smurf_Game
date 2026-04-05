namespace SmurfGame.Presentation.ViewModels;

public class EndGameViewModel : ViewModelBase
{
    private string _resultTitle = "Victoire";
    private string _summary = string.Empty;

    public string ResultTitle
    {
        get => _resultTitle;
        set => SetProperty(ref _resultTitle, value);
    }

    public string Summary
    {
        get => _summary;
        set => SetProperty(ref _summary, value);
    }

    public RelayCommand ReplayCommand { get; }

    public RelayCommand BackToMenuCommand { get; }

    public EndGameViewModel(Action onReplay, Action onBackToMenu)
    {
        ReplayCommand = new RelayCommand(onReplay);
        BackToMenuCommand = new RelayCommand(onBackToMenu);
    }
}

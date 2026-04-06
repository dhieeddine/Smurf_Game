using SmurfGame.Data.Entities;
using SmurfGame.Data.Services;
using SmurfGame.Presentation.Models;

namespace SmurfGame.Presentation.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IGameLogicService _gameLogicService;
    private ViewModelBase _currentViewModel;

    private readonly HomeViewModel _home;
    private readonly SetupViewModel _setup;
    private readonly HelpViewModel _help;
    private readonly EndGameViewModel _end;
    private GameViewModel _game;

    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public MainViewModel(IGameLogicService gameLogicService)
    {
        _gameLogicService = gameLogicService;
        _home = new HomeViewModel(OpenSetup, ContinueGame, OpenHelp, ExitGame);
        _setup = new SetupViewModel(StartGame, BackToHome);
        _help = new HelpViewModel(BackToHome);
        _end = new EndGameViewModel(RestartGame, BackToHome);
        _game = BuildGameViewModel();

        _currentViewModel = _home;
    }

    private GameViewModel BuildGameViewModel()
    {
        return new GameViewModel(_gameLogicService, BackToHome, FinishSession, PlayerCharacterType.NormalSmurf, DifficultyLevel.Easy);
    }

    private GameViewModel BuildGameViewModel(PlayerCharacterType playerCharacter, DifficultyLevel difficulty)
    {
        return new GameViewModel(_gameLogicService, BackToHome, FinishSession, playerCharacter, difficulty);
    }

    private void OpenSetup() => CurrentViewModel = _setup;

    private void ContinueGame() => CurrentViewModel = _game;

    private void OpenHelp() => CurrentViewModel = _help;

    private static void ExitGame() => System.Windows.Application.Current.Shutdown();

    private void StartGame(DifficultyLevel difficulty, PlayerCharacterType playerCharacter)
    {
        _game = BuildGameViewModel(playerCharacter, difficulty);
        _ = _game.ConfigureAsync(difficulty, SmurfSpecialty.Explorer);
        CurrentViewModel = _game;
    }

    private void FinishSession()
    {
        _end.ResultTitle = _game.SessionStatus == "Défaite" ? "Défaite" : "Victoire";
        _end.Summary = $"Santé restante: {_game.HealthText}\n" +
                       $"Position finale: {_game.PlayerPosition}\n" +
                       $"Difficulté: {_game.Difficulty}\n" +
                       $"Spécialité: {_game.Specialty}\n" +
                       $"Événements enregistrés: {_game.EventLogs.Count}";

        CurrentViewModel = _end;
    }

    private void RestartGame()
    {
        CurrentViewModel = _setup;
    }

    private void BackToHome()
    {
        CurrentViewModel = _home;
    }
}

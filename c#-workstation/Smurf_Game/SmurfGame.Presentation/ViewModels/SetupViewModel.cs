using SmurfGame.Data.Entities;
using SmurfGame.Presentation.Models;
using SmurfGame.Presentation.Services;

namespace SmurfGame.Presentation.ViewModels;

public class SetupViewModel : ViewModelBase
{
    private DifficultyLevel _selectedDifficulty = DifficultyLevel.Easy;
    private PlayerCharacterType _selectedCharacter = PlayerCharacterType.NormalSmurf;
    private readonly IAssetService _assetService = new AssetService();

    public IEnumerable<DifficultyLevel> Difficulties { get; } = Enum.GetValues<DifficultyLevel>();

    public PlayerCharacterType SelectedCharacter
    {
        get => _selectedCharacter;
        set
        {
            if (SetProperty(ref _selectedCharacter, value))
            {
                RaisePropertyChanged(nameof(IsNormalSmurfSelected));
                RaisePropertyChanged(nameof(IsBigSmurfSelected));
            }
        }
    }

    public bool IsNormalSmurfSelected
    {
        get => SelectedCharacter == PlayerCharacterType.NormalSmurf;
        set
        {
            if (value)
            {
                SelectedCharacter = PlayerCharacterType.NormalSmurf;
            }
        }
    }

    public bool IsBigSmurfSelected
    {
        get => SelectedCharacter == PlayerCharacterType.BigSmurf;
        set
        {
            if (value)
            {
                SelectedCharacter = PlayerCharacterType.BigSmurf;
            }
        }
    }

    public int NormalSmurfHealth => 70;

    public int BigSmurfHealth => 100;

    public string NormalSmurfImage => _assetService.Resolve("smurfFront");

    public string BigSmurfImage => _assetService.Resolve("bigSmurfFront");

    public DifficultyLevel SelectedDifficulty
    {
        get => _selectedDifficulty;
        set => SetProperty(ref _selectedDifficulty, value);
    }

    public RelayCommand StartCommand { get; }

    public RelayCommand BackCommand { get; }

    public RelayCommand SelectNormalSmurfCommand { get; }

    public RelayCommand SelectBigSmurfCommand { get; }

    public SetupViewModel(Action<DifficultyLevel, PlayerCharacterType> onStart, Action onBack)
    {
        StartCommand = new RelayCommand(() => onStart(SelectedDifficulty, SelectedCharacter));
        BackCommand = new RelayCommand(onBack);
        SelectNormalSmurfCommand = new RelayCommand(() => SelectedCharacter = PlayerCharacterType.NormalSmurf);
        SelectBigSmurfCommand = new RelayCommand(() => SelectedCharacter = PlayerCharacterType.BigSmurf);
    }
}

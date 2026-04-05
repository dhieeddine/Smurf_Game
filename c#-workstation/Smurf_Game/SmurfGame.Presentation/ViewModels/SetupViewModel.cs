using SmurfGame.Data.Entities;

namespace SmurfGame.Presentation.ViewModels;

public class SetupViewModel : ViewModelBase
{
    private DifficultyLevel _selectedDifficulty = DifficultyLevel.Easy;
    private SmurfSpecialty _selectedSpecialty = SmurfSpecialty.Healer;

    public IEnumerable<DifficultyLevel> Difficulties { get; } = Enum.GetValues<DifficultyLevel>();

    public IEnumerable<SmurfSpecialty> Specialties { get; } = Enum.GetValues<SmurfSpecialty>();

    public DifficultyLevel SelectedDifficulty
    {
        get => _selectedDifficulty;
        set => SetProperty(ref _selectedDifficulty, value);
    }

    public SmurfSpecialty SelectedSpecialty
    {
        get => _selectedSpecialty;
        set => SetProperty(ref _selectedSpecialty, value);
    }

    public RelayCommand StartCommand { get; }

    public RelayCommand BackCommand { get; }

    public SetupViewModel(Action<DifficultyLevel, SmurfSpecialty> onStart, Action onBack)
    {
        StartCommand = new RelayCommand(() => onStart(SelectedDifficulty, SelectedSpecialty));
        BackCommand = new RelayCommand(onBack);
    }
}

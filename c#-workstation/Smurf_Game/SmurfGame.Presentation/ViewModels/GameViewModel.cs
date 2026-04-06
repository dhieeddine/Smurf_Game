using System.Collections.ObjectModel;
using SmurfGame.Data.Entities;
using SmurfGame.Data.Services;
using SmurfGame.Presentation.Models;
using SmurfGame.Presentation.Services;
using System.Windows.Threading;

namespace SmurfGame.Presentation.ViewModels;

public class GameViewModel : ViewModelBase
{
    private const int HorizontalMinX = -10;
    private const int HorizontalMaxX = 10;
    private const int VerticalMinY = -10;
    private const int VerticalMaxY = 10;
    private const int RequiredFlagsToWin = 2;

    private readonly IGameLogicService _gameLogicService;
    private readonly IAssetService _assetService;
    private readonly Action _onEnd;
    private readonly PlayerCharacterType _selectedCharacter;
    private readonly int _initialSpiderCount;
    private readonly int _initialBzzFlyCount;
    private readonly int _initialBerryCount;
    private readonly int _initialPotionCountPerType;
    private readonly int _itemMovementStepsPerTick;
    private readonly int _bugMovementStepsPerTick;
    private readonly int _potionTimerIntervalMs;
    private readonly int _forestTimerIntervalMs;
    private readonly double _spawnRedPotionChance;
    private readonly double _spawnBluePotionChance;
    private readonly double _spawnSpiderChance;
    private readonly double _spawnBzzFlyChance;

    private int _playerX;
    private int _playerY;
    private int _playerHealth = 80;
    private int _playerMaxHealth = 100;
    private string _sessionStatus = "En cours";
    private readonly DispatcherTimer _potionMovementTimer;
    private readonly DispatcherTimer _forestRunTimer;
    private readonly Random _rng = new();
    private readonly Dictionary<string, int> _bugDirections = new();

    private int _gridMinX;
    private int _gridMaxX;
    private int _gridMinY;
    private int _gridMaxY;
    private bool _isSessionFinished;
    private int _terrainIndex = 1;
    private int _completedPathCount;
    private string _gameBackground = string.Empty;

    public ObservableCollection<GameGridCell> GridCells { get; } = [];

    public ObservableCollection<string> EventLogs { get; } = [];

    public string GameBackground
    {
        get => _gameBackground;
        private set => SetProperty(ref _gameBackground, value);
    }

    public int GridRows => (_gridMaxY - _gridMinY) + 1;

    public int GridColumns => (_gridMaxX - _gridMinX) + 1;

    public string SmurfPortrait => _selectedCharacter == PlayerCharacterType.BigSmurf
        ? _assetService.Resolve("bigSmurfFront")
        : _assetService.Resolve("smurf");

    public string GrandSmurfPortrait => _assetService.Resolve("grandSmurfFront");

    public string PlayerName => "Schtroumpf Aventurier";

    public string Specialty => _specialty;
    private string _specialty = "Healer";

    public string Difficulty => _difficulty;
    private string _difficulty = "Easy";

    public int PlayerX
    {
        get => _playerX;
        private set
        {
            if (SetProperty(ref _playerX, value))
            {
                RaisePropertyChanged(nameof(PlayerPosition));
            }
        }
    }

    public int PlayerY
    {
        get => _playerY;
        private set
        {
            if (SetProperty(ref _playerY, value))
            {
                RaisePropertyChanged(nameof(PlayerPosition));
            }
        }
    }

    public string PlayerPosition => $"X={PlayerX} / Y={PlayerY}";

    public int PlayerHealth
    {
        get => _playerHealth;
        private set
        {
            if (SetProperty(ref _playerHealth, value))
            {
                RaisePropertyChanged(nameof(HealthRatio));
                RaisePropertyChanged(nameof(HealthText));
            }
        }
    }

    public int PlayerMaxHealth
    {
        get => _playerMaxHealth;
        private set
        {
            if (SetProperty(ref _playerMaxHealth, value))
            {
                RaisePropertyChanged(nameof(HealthRatio));
                RaisePropertyChanged(nameof(HealthText));
            }
        }
    }

    public double HealthRatio => PlayerMaxHealth == 0 ? 0 : (double)PlayerHealth / PlayerMaxHealth;

    public string HealthText => $"{PlayerHealth} / {PlayerMaxHealth}";

    public string SessionStatus
    {
        get => _sessionStatus;
        set => SetProperty(ref _sessionStatus, value);
    }

    public RelayCommand MoveUpCommand { get; }

    public RelayCommand MoveDownCommand { get; }

    public RelayCommand MoveLeftCommand { get; }

    public RelayCommand MoveRightCommand { get; }

    public RelayCommand UseBluePotionCommand { get; }

    public RelayCommand PauseCommand { get; }

    public RelayCommand EndSessionCommand { get; }

    public GameViewModel(IGameLogicService gameLogicService, Action onPause, Action onEnd, PlayerCharacterType selectedCharacter, DifficultyLevel selectedDifficulty)
    {
        _gameLogicService = gameLogicService;
        _assetService = new AssetService();
        _onEnd = onEnd;
        _selectedCharacter = selectedCharacter;
        _difficulty = selectedDifficulty.ToString();

        var settings = GetDifficultySettings(selectedDifficulty);
        _initialSpiderCount = settings.InitialSpiderCount;
        _initialBzzFlyCount = settings.InitialBzzFlyCount;
        _initialBerryCount = settings.InitialBerryCount;
        _initialPotionCountPerType = settings.InitialPotionCountPerType;
        _itemMovementStepsPerTick = settings.ItemMovementStepsPerTick;
        _bugMovementStepsPerTick = settings.BugMovementStepsPerTick;
        _potionTimerIntervalMs = settings.PotionTimerIntervalMs;
        _forestTimerIntervalMs = settings.ForestTimerIntervalMs;
        _spawnRedPotionChance = settings.SpawnRedPotionChance;
        _spawnBluePotionChance = settings.SpawnBluePotionChance;
        _spawnSpiderChance = settings.SpawnSpiderChance;
        _spawnBzzFlyChance = settings.SpawnBzzFlyChance;

        GameBackground = _assetService.Resolve("background");

        if (_selectedCharacter == PlayerCharacterType.BigSmurf)
        {
            PlayerMaxHealth = 100;
            PlayerHealth = 100;
        }
        else
        {
            PlayerMaxHealth = 70;
            PlayerHealth = 70;
        }

        MoveUpCommand = new RelayCommand(() => Move(0, -1));
        MoveDownCommand = new RelayCommand(() => Move(0, 1));
        MoveLeftCommand = new RelayCommand(() => Move(-1, 0));
        MoveRightCommand = new RelayCommand(() => Move(1, 0));
        UseBluePotionCommand = new RelayCommand(UseBluePotion);
        PauseCommand = new RelayCommand(onPause);
        EndSessionCommand = new RelayCommand(onEnd);

        BuildGrid(HorizontalMinX, HorizontalMaxX, VerticalMinY, VerticalMaxY);
        PlaceInitialEntities();
        AddLog("Session démarrée dans la forêt magique.");

        _potionMovementTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(_potionTimerIntervalMs)
        };
        _potionMovementTimer.Tick += (_, _) =>
        {
            for (var i = 0; i < _itemMovementStepsPerTick; i++)
            {
                MoveItemsVertically();
            }
            SpawnMorePotions();
        };
        _potionMovementTimer.Start();

        _forestRunTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(_forestTimerIntervalMs)
        };
        _forestRunTimer.Tick += (_, _) =>
        {
            for (var i = 0; i < _bugMovementStepsPerTick; i++)
            {
                AdvanceForestRunner();
            }
            SpawnMoreBugs();
        };
        _forestRunTimer.Start();
    }

    public async Task ConfigureAsync(DifficultyLevel difficulty, SmurfSpecialty specialty)
    {
        _difficulty = difficulty.ToString();
        _specialty = specialty.ToString();
        RaisePropertyChanged(nameof(Difficulty));
        RaisePropertyChanged(nameof(Specialty));

        AddLog($"Configuration: difficulté={_difficulty}, spécialité={_specialty}");

        try
        {
            var session = await _gameLogicService.CreateSessionAsync($"Smurf Session {DateTime.Now:yyyyMMdd-HHmmss}", difficulty);
            AddLog($"Session persistée (ID={session.Id}).");
        }
        catch (Exception ex)
        {
            AddLog($"Mode local (persistance indisponible): {ex.Message}");
        }
    }

    private void BuildGrid(int minX, int maxX, int minY, int maxY)
    {
        _gridMinX = minX;
        _gridMaxX = maxX;
        _gridMinY = minY;
        _gridMaxY = maxY;

        GridCells.Clear();
        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                GridCells.Add(new GameGridCell
                {
                    X = x,
                    Y = y,
                    EntityType = CellEntityType.None,
                    Name = string.Empty,
                    SpriteUrl = string.Empty
                });
            }
        }

        RaisePropertyChanged(nameof(GridRows));
        RaisePropertyChanged(nameof(GridColumns));
    }

    private void PlaceInitialEntities()
    {
        _bugDirections.Clear();

        var smurfCell = PlaceRandomEntity(CellEntityType.Smurf, "Schtroumpf", ResolvePlayerSprite(0, 1));
        if (smurfCell is not null)
        {
            PlayerX = smurfCell.X;
            PlayerY = smurfCell.Y;
        }

        for (var i = 0; i < _initialSpiderCount; i++)
        {
            var spiderCell = PlaceRandomEntity(CellEntityType.Spider, "Spider", _assetService.Resolve("spider"));
            if (spiderCell is not null)
            {
                _bugDirections[GetBugKey(spiderCell.X, spiderCell.Y, CellEntityType.Spider)] = _rng.Next(2) == 0 ? -1 : 1;
            }
        }

        for (var i = 0; i < _initialBzzFlyCount; i++)
        {
            var bzzFlyCell = PlaceRandomEntity(CellEntityType.BzzFly, "BzzFly", _assetService.Resolve("bzzfly"));
            if (bzzFlyCell is not null)
            {
                _bugDirections[GetBugKey(bzzFlyCell.X, bzzFlyCell.Y, CellEntityType.BzzFly)] = _rng.Next(2) == 0 ? -1 : 1;
            }
        }

        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        for (var i = 0; i < _initialBerryCount; i++)
        {
            PlaceRandomEntity(CellEntityType.Berry, "Berry", _assetService.Resolve("berry"));
        }

        for (var i = 0; i < _initialPotionCountPerType; i++)
        {
            PlaceRandomEntity(CellEntityType.RedPotion, "Red Potion", _assetService.Resolve("redPotion"));
            PlaceRandomEntity(CellEntityType.BluePotion, "Blue Potion", _assetService.Resolve("bluePotion"));
        }

        PlaceFlag();
    }

    private void Move(int dx, int dy)
    {
        if (_isSessionFinished)
        {
            return;
        }

        var nextX = PlayerX + dx;
        var nextY = PlayerY + dy;

        if (nextX < HorizontalMinX || nextX > HorizontalMaxX || nextY < VerticalMinY || nextY > VerticalMaxY)
        {
            AddLog("Limite du terrain atteinte.");
            return;
        }

        var destinationCell = GridCells.FirstOrDefault(c => c.X == nextX && c.Y == nextY);
        if (destinationCell is null)
        {
            AddLog("Limite de la carte atteinte.");
            return;
        }

        if (destinationCell.EntityType == CellEntityType.Obstacle)
        {
            AddLog("Obstacle détecté: passage bloqué.");
            return;
        }

        var encounteredType = destinationCell.EntityType;

        ClearEntity(PlayerX, PlayerY, CellEntityType.Smurf);

        PlayerX = nextX;
        PlayerY = nextY;

        SetCellEntity(PlayerX, PlayerY, CellEntityType.Smurf, "Schtroumpf", ResolvePlayerSprite(dx, dy));

        AddLog($"Déplacement du Schtroumpf vers {PlayerPosition}");
        CheckPickup(encounteredType);
    }

    private void CheckPickup(CellEntityType encounteredType)
    {
        if (encounteredType == CellEntityType.None)
        {
            return;
        }

        ApplyEncounterEffect(encounteredType);
    }

    private void ApplyEncounterEffect(CellEntityType encounteredType)
    {

        switch (encounteredType)
        {
            case CellEntityType.GrandSmurf:
                AddLog("Grand Schtroumpf: 'Continue, petit Schtroumpf !'");
                break;
            case CellEntityType.Flag:
                AddLog("Drapeau atteint !");
                HandleFlagReached();
                break;
            case CellEntityType.Berry:
                PlayerHealth = Math.Min(PlayerMaxHealth, PlayerHealth + 10);
                AddLog("Le Schtroumpf a ramassé une baie (+10 PV)");
                PlaceRandomEntity(CellEntityType.Berry, "Berry", _assetService.Resolve("berry"));
                break;
            case CellEntityType.RedPotion:
                PlayerHealth = Math.Min(PlayerMaxHealth, PlayerHealth + 25);
                AddLog("Potion rouge consommée (+25 PV)");
                break;
            case CellEntityType.BluePotion:
                AddLog("Potion bleue trouvée: active un soin pour toutes les créatures.");
                UseBluePotion();
                break;
            case CellEntityType.Spider:
                PlayerHealth = Math.Max(0, PlayerHealth - 20);
                AddLog("Un Spider bloque le passage (-20 PV)");
                SpawnBugAtRandomPosition(CellEntityType.Spider);
                break;
            case CellEntityType.BzzFly:
                PlayerHealth = Math.Max(0, PlayerHealth - 12);
                AddLog("Une BzzFly attaque (-12 PV)");
                SpawnBugAtRandomPosition(CellEntityType.BzzFly);
                break;
        }

        if (PlayerHealth == 0)
        {
            SessionStatus = "Défaite";
            AddLog("Le Schtroumpf est à 0 PV.");
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (_isSessionFinished)
        {
            return;
        }

        _isSessionFinished = true;
        _potionMovementTimer.Stop();
        _forestRunTimer.Stop();
        _onEnd();
    }

    private void MoveToNextTerrain()
    {
        _terrainIndex++;
        BuildGrid(HorizontalMinX, HorizontalMaxX, VerticalMinY, VerticalMaxY);
        _bugDirections.Clear();

        PlayerX = 0;
        PlayerY = 3;

        SetCellEntity(PlayerX, PlayerY, CellEntityType.Smurf, "Schtroumpf", ResolvePlayerSprite(0, -1));

        for (var i = 0; i < _initialSpiderCount; i++)
        {
            var spiderCell = PlaceRandomEntity(CellEntityType.Spider, "Spider", _assetService.Resolve("spider"));
            if (spiderCell is not null)
            {
                _bugDirections[GetBugKey(spiderCell.X, spiderCell.Y, CellEntityType.Spider)] = _rng.Next(2) == 0 ? -1 : 1;
            }
        }

        for (var i = 0; i < _initialBzzFlyCount; i++)
        {
            var bzzFlyCell = PlaceRandomEntity(CellEntityType.BzzFly, "BzzFly", _assetService.Resolve("bzzfly"));
            if (bzzFlyCell is not null)
            {
                _bugDirections[GetBugKey(bzzFlyCell.X, bzzFlyCell.Y, CellEntityType.BzzFly)] = _rng.Next(2) == 0 ? -1 : 1;
            }
        }

        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));

        for (var i = 0; i < _initialBerryCount; i++)
        {
            PlaceRandomEntity(CellEntityType.Berry, "Berry", _assetService.Resolve("berry"));
        }

        for (var i = 0; i < _initialPotionCountPerType; i++)
        {
            PlaceRandomEntity(CellEntityType.RedPotion, "Red Potion", _assetService.Resolve("redPotion"));
            PlaceRandomEntity(CellEntityType.BluePotion, "Blue Potion", _assetService.Resolve("bluePotion"));
        }

        PlaceFlag();

        GameBackground = _terrainIndex >= 2 ? _assetService.Resolve("background2") : _assetService.Resolve("background");
        AddLog($"Nouveau terrain atteint: niveau {_terrainIndex}.");
    }

    private void HandleFlagReached()
    {
        _completedPathCount++;

        if (_completedPathCount >= RequiredFlagsToWin)
        {
            TriggerVictory();
            return;
        }

        MoveToNextTerrain();
    }

    private void TriggerVictory()
    {
        _isSessionFinished = true;
        SessionStatus = "Victoire";

        _potionMovementTimer.Stop();
        _forestRunTimer.Stop();
        _bugDirections.Clear();

        BuildGrid(HorizontalMinX, HorizontalMaxX, VerticalMinY, VerticalMaxY);
        GameBackground = _assetService.Resolve("menuBack2");

        PlayerX = 0;
        PlayerY = 0;
        SetCellEntity(PlayerX, PlayerY, CellEntityType.Smurf, "Schtroumpf", ResolvePlayerSprite(0, 1));

        AddLog("Victoire: le Schtroumpf est arrivé dans la nouvelle ville.");
        System.Windows.MessageBox.Show("Bravo ! Vous avez gagné le jeu !", "Victoire", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
    }

    private void PlaceFlag()
    {
        PlaceRandomEntity(CellEntityType.Flag, "Drapeau", _assetService.Resolve("flag"));
    }

    private void UseBluePotion()
    {
        PlayerHealth = Math.Min(PlayerMaxHealth, PlayerHealth + 15);
        AddLog("La potion bleue soigne toutes les créatures de la forêt (+15 PV sur le joueur).");
    }

    private GameGridCell? PlaceRandomEntity(CellEntityType entityType, string name, string spriteUrl)
    {
        var emptyCells = GridCells.Where(c => c.EntityType == CellEntityType.None).ToList();
        if (emptyCells.Count == 0)
        {
            return null;
        }

        var target = emptyCells[_rng.Next(emptyCells.Count)];
        target.EntityType = entityType;
        target.Name = name;
        target.SpriteUrl = spriteUrl;
        return target;
    }

    private void EnsureCellExists(int x, int y)
    {
        if (x >= _gridMinX && x <= _gridMaxX && y >= _gridMinY && y <= _gridMaxY)
        {
            return;
        }

        var newMinX = Math.Min(_gridMinX, x);
        var newMaxX = Math.Max(_gridMaxX, x);
        var newMinY = Math.Min(_gridMinY, y);
        var newMaxY = Math.Max(_gridMaxY, y);

        var existing = GridCells.ToDictionary(c => (c.X, c.Y));
        GridCells.Clear();

        for (var rowY = newMinY; rowY <= newMaxY; rowY++)
        {
            for (var colX = newMinX; colX <= newMaxX; colX++)
            {
                if (existing.TryGetValue((colX, rowY), out var cell))
                {
                    GridCells.Add(cell);
                    continue;
                }

                GridCells.Add(new GameGridCell
                {
                    X = colX,
                    Y = rowY,
                    EntityType = CellEntityType.None,
                    Name = string.Empty,
                    SpriteUrl = string.Empty
                });
            }
        }

        _gridMinX = newMinX;
        _gridMaxX = newMaxX;
        _gridMinY = newMinY;
        _gridMaxY = newMaxY;

        RaisePropertyChanged(nameof(GridRows));
        RaisePropertyChanged(nameof(GridColumns));
    }

    private void SetCellEntity(int x, int y, CellEntityType entityType, string name, string spriteUrl)
    {
        var cell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y);
        if (cell is null)
        {
            return;
        }

        cell.EntityType = entityType;
        cell.Name = name;
        cell.SpriteUrl = spriteUrl;
    }

    private void ClearEntity(int x, int y, CellEntityType expectedEntityType)
    {
        var cell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y && c.EntityType == expectedEntityType);
        if (cell is null)
        {
            return;
        }

        cell.EntityType = CellEntityType.None;
        cell.Name = string.Empty;
        cell.SpriteUrl = string.Empty;
    }

    private void AddLog(string message)
    {
        EventLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    private void MoveItemsVertically()
    {
        MoveItemsOfTypeVertically(CellEntityType.RedPotion, "Red Potion", "redPotion");
        MoveItemsOfTypeVertically(CellEntityType.BluePotion, "Blue Potion", "bluePotion");
    }

    private void MoveItemsOfTypeVertically(CellEntityType itemType, string displayName, string assetKey)
    {
        var items = GridCells
            .Where(c => c.EntityType == itemType)
            .Select(c => (c.X, c.Y))
            .ToList();

        foreach (var (x, y) in items)
        {
            var itemCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y && c.EntityType == itemType);
            if (itemCell is null)
            {
                continue;
            }

            var nextY = itemCell.Y + 1;
            if (nextY > VerticalMaxY)
            {
                itemCell.EntityType = CellEntityType.None;
                itemCell.Name = string.Empty;
                itemCell.SpriteUrl = string.Empty;
                continue;
            }

            if (itemCell.X == PlayerX && nextY == PlayerY)
            {
                itemCell.EntityType = CellEntityType.None;
                itemCell.Name = string.Empty;
                itemCell.SpriteUrl = string.Empty;
                ApplyEncounterEffect(itemType);
                continue;
            }

            var nextCell = GridCells.FirstOrDefault(c => c.X == itemCell.X && c.Y == nextY);

            if (nextCell is null || IsBlockingForMovingEntity(nextCell.EntityType))
            {
                continue;
            }

            itemCell.EntityType = CellEntityType.None;
            itemCell.Name = string.Empty;
            itemCell.SpriteUrl = string.Empty;

            nextCell.EntityType = itemType;
            nextCell.Name = displayName;
            nextCell.SpriteUrl = _assetService.Resolve(assetKey);
        }
    }

    private void SpawnMorePotions()
    {
        if (_rng.NextDouble() < _spawnRedPotionChance)
        {
            SpawnItemAtTop(CellEntityType.RedPotion, "Red Potion", "redPotion");
        }

        if (_rng.NextDouble() < _spawnBluePotionChance)
        {
            SpawnItemAtTop(CellEntityType.BluePotion, "Blue Potion", "bluePotion");
        }
    }

    private void SpawnMoreBugs()
    {
        if (_rng.NextDouble() < _spawnSpiderChance)
        {
            SpawnBugAtRandomPosition(CellEntityType.Spider);
        }

        if (_rng.NextDouble() < _spawnBzzFlyChance)
        {
            SpawnBugAtRandomPosition(CellEntityType.BzzFly);
        }
    }

    private void SpawnItemAtTop(CellEntityType itemType, string displayName, string assetKey)
    {
        var topEmpty = GridCells
            .Where(c => c.EntityType == CellEntityType.None)
            .Where(c => c.X >= HorizontalMinX && c.X <= HorizontalMaxX)
            .Where(c => c.Y == VerticalMinY)
            .ToList();

        if (topEmpty.Count == 0)
        {
            return;
        }

        var cell = topEmpty[_rng.Next(topEmpty.Count)];
        cell.EntityType = itemType;
        cell.Name = displayName;
        cell.SpriteUrl = _assetService.Resolve(assetKey);
    }

    private void MoveBugsHorizontally()
    {
        CleanupBugDirections();

        var bugs = GridCells
            .Where(c => c.EntityType is CellEntityType.Spider or CellEntityType.BzzFly)
            .Select(c => (c.X, c.Y, c.EntityType))
            .ToList();

        foreach (var (x, y, bugType) in bugs)
        {
            var bugCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y && c.EntityType == bugType);
            if (bugCell is null)
            {
                continue;
            }

            var oldKey = GetBugKey(x, y, bugType);
            var direction = _bugDirections.TryGetValue(oldKey, out var savedDirection)
                ? savedDirection
                : (_rng.Next(2) == 0 ? -1 : 1);

            var nextX = x + direction;

            if (nextX < HorizontalMinX || nextX > HorizontalMaxX)
            {
                direction *= -1;
                nextX = x + direction;
            }

            var nextCell = GridCells.FirstOrDefault(c => c.X == nextX && c.Y == y);

            if (nextX == PlayerX && y == PlayerY)
            {
                bugCell.EntityType = CellEntityType.None;
                bugCell.Name = string.Empty;
                bugCell.SpriteUrl = string.Empty;
                _bugDirections.Remove(oldKey);
                ApplyEncounterEffect(bugType);
                SpawnBugAtRandomPosition(bugType);
                continue;
            }

            if (nextCell is null)
            {
                bugCell.EntityType = CellEntityType.None;
                bugCell.Name = string.Empty;
                bugCell.SpriteUrl = string.Empty;
                _bugDirections.Remove(oldKey);
                SpawnBugAtRandomPosition(bugType);
                continue;
            }

            if (IsBlockingForMovingEntity(nextCell.EntityType))
            {
                _bugDirections[oldKey] = -direction;
                continue;
            }

            bugCell.EntityType = CellEntityType.None;
            bugCell.Name = string.Empty;
            bugCell.SpriteUrl = string.Empty;

            nextCell.EntityType = bugType;
            nextCell.Name = bugType == CellEntityType.Spider ? "Spider" : "BzzFly";
            nextCell.SpriteUrl = _assetService.Resolve(bugType == CellEntityType.Spider ? "spider" : "bzzfly");

            _bugDirections.Remove(oldKey);
            _bugDirections[GetBugKey(nextX, y, bugType)] = direction;
        }
    }

    private void AdvanceForestRunner()
    {
        MoveObstaclesDownRunner();
        MoveBugsDownRunner();
    }

    private void MoveObstaclesDownRunner()
    {
        var obstacles = GridCells
            .Where(c => c.EntityType == CellEntityType.Obstacle)
            .Select(c => (c.X, c.Y))
            .ToList();

        foreach (var (x, y) in obstacles)
        {
            var obstacleCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y && c.EntityType == CellEntityType.Obstacle);
            if (obstacleCell is null)
            {
                continue;
            }

            var nextY = y + 1;
            if (nextY > VerticalMaxY)
            {
                obstacleCell.EntityType = CellEntityType.None;
                obstacleCell.Name = string.Empty;
                obstacleCell.SpriteUrl = string.Empty;
                continue;
            }

            if (x == PlayerX && nextY == PlayerY)
            {
                AddLog("Obstacle devant le Schtroumpf : chemin bloqué.");
                obstacleCell.EntityType = CellEntityType.None;
                obstacleCell.Name = string.Empty;
                obstacleCell.SpriteUrl = string.Empty;
                continue;
            }

            var nextCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == nextY);
            if (nextCell is null || IsBlockingForMovingEntity(nextCell.EntityType))
            {
                continue;
            }

            obstacleCell.EntityType = CellEntityType.None;
            obstacleCell.Name = string.Empty;
            obstacleCell.SpriteUrl = string.Empty;

            nextCell.EntityType = CellEntityType.Obstacle;
            nextCell.Name = "Rocher";
            nextCell.SpriteUrl = _assetService.Resolve("obstacle");
        }
    }

    private void MoveBugsDownRunner()
    {
        var bugs = GridCells
            .Where(c => c.EntityType is CellEntityType.Spider or CellEntityType.BzzFly)
            .Select(c => (c.X, c.Y, c.EntityType))
            .ToList();

        foreach (var (x, y, bugType) in bugs)
        {
            var bugCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == y && c.EntityType == bugType);
            if (bugCell is null)
            {
                continue;
            }

            var oldKey = GetBugKey(x, y, bugType);
            var direction = _bugDirections.TryGetValue(oldKey, out var savedDirection)
                ? savedDirection
                : (_rng.Next(2) == 0 ? -1 : 1);

            var nextY = y + 1;
            if (nextY > VerticalMaxY)
            {
                bugCell.EntityType = CellEntityType.None;
                bugCell.Name = string.Empty;
                bugCell.SpriteUrl = string.Empty;
                _bugDirections.Remove(oldKey);
                SpawnBugAtRandomPosition(bugType);
                continue;
            }

            if (x == PlayerX && nextY == PlayerY)
            {
                bugCell.EntityType = CellEntityType.None;
                bugCell.Name = string.Empty;
                bugCell.SpriteUrl = string.Empty;
                _bugDirections.Remove(oldKey);
                ApplyEncounterEffect(bugType);
                SpawnBugAtRandomPosition(bugType);
                continue;
            }

            var nextCell = GridCells.FirstOrDefault(c => c.X == x && c.Y == nextY);
            if (nextCell is null || nextCell.EntityType != CellEntityType.None)
            {
                continue;
            }

            bugCell.EntityType = CellEntityType.None;
            bugCell.Name = string.Empty;
            bugCell.SpriteUrl = string.Empty;

            nextCell.EntityType = bugType;
            nextCell.Name = bugType == CellEntityType.Spider ? "Spider" : "BzzFly";
            nextCell.SpriteUrl = _assetService.Resolve(bugType == CellEntityType.Spider ? "spider" : "bzzfly");

            _bugDirections.Remove(oldKey);
            _bugDirections[GetBugKey(x, nextY, bugType)] = direction;
        }
    }

    private void SpawnBugAtRandomPosition(CellEntityType bugType)
    {
        var emptyCells = GridCells
            .Where(c => c.EntityType == CellEntityType.None)
            .Where(c => c.X >= HorizontalMinX && c.X <= HorizontalMaxX)
            .Where(c => c.Y == VerticalMinY)
            .ToList();

        if (emptyCells.Count == 0)
        {
            emptyCells = GridCells
                .Where(c => c.EntityType == CellEntityType.None)
                .Where(c => c.X >= HorizontalMinX && c.X <= HorizontalMaxX)
                .ToList();
        }

        if (emptyCells.Count == 0)
        {
            return;
        }

        var target = emptyCells[_rng.Next(emptyCells.Count)];
        target.EntityType = bugType;
        target.Name = bugType == CellEntityType.Spider ? "Spider" : "BzzFly";
        target.SpriteUrl = _assetService.Resolve(bugType == CellEntityType.Spider ? "spider" : "bzzfly");

        _bugDirections[GetBugKey(target.X, target.Y, bugType)] = _rng.Next(2) == 0 ? -1 : 1;
    }

    private void SpawnObstacleAtTop()
    {
        var topEmpty = GridCells
            .Where(c => c.EntityType == CellEntityType.None)
            .Where(c => c.X >= HorizontalMinX && c.X <= HorizontalMaxX)
            .Where(c => c.Y == VerticalMinY)
            .ToList();

        if (topEmpty.Count == 0)
        {
            return;
        }

        var cell = topEmpty[_rng.Next(topEmpty.Count)];
        cell.EntityType = CellEntityType.Obstacle;
        cell.Name = "Rocher";
        cell.SpriteUrl = _assetService.Resolve("obstacle");
    }

    private void CleanupBugDirections()
    {
        var validKeys = GridCells
            .Where(c => c.EntityType is CellEntityType.Spider or CellEntityType.BzzFly)
            .Select(c => GetBugKey(c.X, c.Y, c.EntityType))
            .ToHashSet();

        foreach (var key in _bugDirections.Keys.Where(k => !validKeys.Contains(k)).ToList())
        {
            _bugDirections.Remove(key);
        }
    }

    private static string GetBugKey(int x, int y, CellEntityType type)
    {
        return $"{x}:{y}:{type}";
    }

    private static bool IsBlockingForMovingEntity(CellEntityType entityType)
    {
        return entityType switch
        {
            CellEntityType.None => false,
            CellEntityType.Berry => false,
            CellEntityType.Flag => false,
            _ => true
        };
    }

    private string ResolvePlayerSprite(int dx, int dy)
    {
        if (_selectedCharacter == PlayerCharacterType.BigSmurf)
        {
            return _assetService.Resolve("bigSmurfFront");
        }

        return _assetService.Resolve(ResolveSmurfDirectionSprite(dx, dy));
    }

    private string ResolveGrandSmurfSprite()
    {
        var directionKey = _rng.Next(4) switch
        {
            0 => "grandSmurfBack",
            1 => "grandSmurfLeft",
            2 => "grandSmurfRight",
            _ => "grandSmurfFront"
        };

        return _assetService.Resolve(directionKey);
    }

    private static string ResolveSmurfDirectionSprite(int dx, int dy)
    {
        if (dy < 0)
        {
            return "smurfBack";
        }

        if (dy > 0)
        {
            return "smurfFront";
        }

        if (dx < 0)
        {
            return "smurfLeft";
        }

        if (dx > 0)
        {
            return "smurfRight";
        }

        return "smurfFront";
    }

    private static DifficultySettings GetDifficultySettings(DifficultyLevel difficulty)
    {
        return difficulty switch
        {
            DifficultyLevel.Hard => new DifficultySettings(
                InitialSpiderCount: 3,
                InitialBzzFlyCount: 3,
                InitialBerryCount: 4,
                InitialPotionCountPerType: 3,
                ItemMovementStepsPerTick: 2,
                BugMovementStepsPerTick: 2,
                PotionTimerIntervalMs: 450,
                ForestTimerIntervalMs: 450,
                SpawnRedPotionChance: 0.45,
                SpawnBluePotionChance: 0.40,
                SpawnSpiderChance: 0.70,
                SpawnBzzFlyChance: 0.65),
            DifficultyLevel.Normal => new DifficultySettings(
                InitialSpiderCount: 2,
                InitialBzzFlyCount: 2,
                InitialBerryCount: 3,
                InitialPotionCountPerType: 2,
                ItemMovementStepsPerTick: 1,
                BugMovementStepsPerTick: 1,
                PotionTimerIntervalMs: 500,
                ForestTimerIntervalMs: 550,
                SpawnRedPotionChance: 0.35,
                SpawnBluePotionChance: 0.30,
                SpawnSpiderChance: 0.55,
                SpawnBzzFlyChance: 0.50),
            _ => new DifficultySettings(
                InitialSpiderCount: 1,
                InitialBzzFlyCount: 1,
                InitialBerryCount: 3,
                InitialPotionCountPerType: 1,
                ItemMovementStepsPerTick: 1,
                BugMovementStepsPerTick: 1,
                PotionTimerIntervalMs: 550,
                ForestTimerIntervalMs: 700,
                SpawnRedPotionChance: 0.25,
                SpawnBluePotionChance: 0.20,
                SpawnSpiderChance: 0.40,
                SpawnBzzFlyChance: 0.35)
        };
    }

    private readonly record struct DifficultySettings(
        int InitialSpiderCount,
        int InitialBzzFlyCount,
        int InitialBerryCount,
        int InitialPotionCountPerType,
        int ItemMovementStepsPerTick,
        int BugMovementStepsPerTick,
        int PotionTimerIntervalMs,
        int ForestTimerIntervalMs,
        double SpawnRedPotionChance,
        double SpawnBluePotionChance,
        double SpawnSpiderChance,
        double SpawnBzzFlyChance);
}

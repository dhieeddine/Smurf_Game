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

    private readonly IGameLogicService _gameLogicService;
    private readonly IAssetService _assetService;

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

    public ObservableCollection<GameGridCell> GridCells { get; } = [];

    public ObservableCollection<string> EventLogs { get; } = [];

    public int GridRows => (_gridMaxY - _gridMinY) + 1;

    public int GridColumns => (_gridMaxX - _gridMinX) + 1;

    public string SmurfPortrait => _assetService.Resolve("smurf");

    public string GrandSmurfPortrait => _assetService.Resolve("grandSmurf");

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

    public GameViewModel(IGameLogicService gameLogicService, Action onPause, Action onEnd)
    {
        _gameLogicService = gameLogicService;
        _assetService = new AssetService();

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
            Interval = TimeSpan.FromMilliseconds(550)
        };
        _potionMovementTimer.Tick += (_, _) => MoveItemsVertically();
        _potionMovementTimer.Start();

        _forestRunTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(700)
        };
        _forestRunTimer.Tick += (_, _) => AdvanceForestRunner();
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

        var smurfCell = PlaceRandomEntity(CellEntityType.Smurf, "Schtroumpf", _assetService.Resolve("smurfFront"));
        if (smurfCell is not null)
        {
            PlayerX = smurfCell.X;
            PlayerY = smurfCell.Y;
        }

        PlaceRandomEntity(CellEntityType.GrandSmurf, "Grand Schtroumpf", _assetService.Resolve("grandSmurf"));

        var spiderCell = PlaceRandomEntity(CellEntityType.Spider, "Spider", _assetService.Resolve("spider"));
        if (spiderCell is not null)
        {
            _bugDirections[GetBugKey(spiderCell.X, spiderCell.Y, CellEntityType.Spider)] = _rng.Next(2) == 0 ? -1 : 1;
        }

        var bzzFlyCell = PlaceRandomEntity(CellEntityType.BzzFly, "BzzFly", _assetService.Resolve("bzzfly"));
        if (bzzFlyCell is not null)
        {
            _bugDirections[GetBugKey(bzzFlyCell.X, bzzFlyCell.Y, CellEntityType.BzzFly)] = _rng.Next(2) == 0 ? -1 : 1;
        }

        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Obstacle, "Rocher", _assetService.Resolve("obstacle"));
        PlaceRandomEntity(CellEntityType.Berry, "Berry", _assetService.Resolve("berry"));
        PlaceRandomEntity(CellEntityType.RedPotion, "Red Potion", _assetService.Resolve("redPotion"));
        PlaceRandomEntity(CellEntityType.BluePotion, "Blue Potion", _assetService.Resolve("bluePotion"));
    }

    private void Move(int dx, int dy)
    {
        var nextX = PlayerX + dx;
        var nextY = PlayerY + dy;

        EnsureCellExists(nextX, nextY);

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

        var directionSprite = ResolveSmurfDirectionSprite(dx, dy);
        SetCellEntity(PlayerX, PlayerY, CellEntityType.Smurf, "Schtroumpf", _assetService.Resolve(directionSprite));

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
            case CellEntityType.Berry:
                PlayerHealth = Math.Min(PlayerMaxHealth, PlayerHealth + 10);
                AddLog("Le Schtroumpf a ramassé une baie (+10 PV)");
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
        }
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
        MoveItemVertically(CellEntityType.Berry, "Berry", "berry");
        MoveItemVertically(CellEntityType.RedPotion, "Red Potion", "redPotion");
        MoveItemVertically(CellEntityType.BluePotion, "Blue Potion", "bluePotion");
    }

    private void MoveItemVertically(CellEntityType itemType, string displayName, string assetKey)
    {
        var itemCell = GridCells.FirstOrDefault(c => c.EntityType == itemType);
        if (itemCell is null)
        {
            return;
        }

        var nextY = itemCell.Y + 1;
        if (nextY > VerticalMaxY)
        {
            itemCell.EntityType = CellEntityType.None;
            itemCell.Name = string.Empty;
            itemCell.SpriteUrl = string.Empty;
            return;
        }

        if (itemCell.X == PlayerX && nextY == PlayerY)
        {
            itemCell.EntityType = CellEntityType.None;
            itemCell.Name = string.Empty;
            itemCell.SpriteUrl = string.Empty;
            ApplyEncounterEffect(itemType);
            return;
        }

        var nextCell = GridCells.FirstOrDefault(c => c.X == itemCell.X && c.Y == nextY);

        if (nextCell is null || nextCell.EntityType != CellEntityType.None)
        {
            return;
        }

        itemCell.EntityType = CellEntityType.None;
        itemCell.Name = string.Empty;
        itemCell.SpriteUrl = string.Empty;

        nextCell.EntityType = itemType;
        nextCell.Name = displayName;
        nextCell.SpriteUrl = _assetService.Resolve(assetKey);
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

            if (nextCell.EntityType != CellEntityType.None)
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
            if (nextCell is null || nextCell.EntityType != CellEntityType.None)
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
}

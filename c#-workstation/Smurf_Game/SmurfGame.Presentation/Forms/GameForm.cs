using Microsoft.EntityFrameworkCore;
using SmurfGame.Data.Data;
using SmurfGame.Presentation.UserControls;
using System.IO;
using System.Windows.Forms;

namespace SmurfGame.Presentation.Forms;

public partial class GameForm : Form
{
    private const int FastBugSpeedThreshold = 7;
    private int backgroundOffsetX = 0;
    private int backgroundOffsetY = 0;
    private int scrollSpeed = 8;
    private int verticalScrollSpeed = 2;
    private PictureBox picBackground = null!;

    private readonly System.Windows.Forms.Timer collisionTimer;
    private readonly System.Windows.Forms.Timer spawnTimer;
    private readonly System.Windows.Forms.Timer backgroundTimer;
    private readonly Random rng = new();

    private readonly List<EnemyUC> activeEnemies = [];
    private readonly List<ObstacleUC> activeObstacles = [];
    private readonly List<ItemUC> activeItems = [];

    private readonly string[] obstaclePaths =
    {
        @"Assets\obstacles\obstacle.png",
        @"Assets\obstacles\obstacle2.png",
        @"Assets\obstacles\obstacle3.png"
    };

    private readonly string[] enemyPaths =
    {
        @"Assets\eneme\spider.png",
        @"Assets\eneme\buzzfly.png"
    };

    private readonly ItemType[] itemTypes =
    {
        ItemType.Berry,
        ItemType.RedPotion,
        ItemType.BluePotion
    };

    private SmurfUC smurf = null!;
    private int smurfHealth;
    private int smurfMaxHealth;
    private int collisionDamage = 10;
    private int collisionCooldown = 0;
    private const int COOLDOWN_TICKS = 20;

    private readonly int currentSmurfId;

    public GameForm(int smurfId = 1, int initialHealth = 100)
    {
        InitializeComponent();

        currentSmurfId = smurfId;
        smurfMaxHealth = Math.Max(1, initialHealth);
        smurfHealth = smurfMaxHealth;

        DoubleBuffered = true;
        KeyPreview = true;

        InitGame();

        collisionTimer = new System.Windows.Forms.Timer
        {
            Interval = 50
        };
        collisionTimer.Tick += CheckCollisions;
        collisionTimer.Start();

        spawnTimer = new System.Windows.Forms.Timer
        {
            Interval = 1500
        };
        spawnTimer.Tick += SpawnRandomEntity;
        spawnTimer.Start();

        backgroundTimer = new System.Windows.Forms.Timer
        {
            Interval = 50
        };
        backgroundTimer.Tick += (_, _) => ScrollBackgroundVertical();
        backgroundTimer.Start();

        Shown += (_, _) => smurf.Focus();
    }

    private void InitGame()
    {
        picBackground = new PictureBox
        {
            Size = new System.Drawing.Size(ClientSize.Width * 3, ClientSize.Height * 3),
            Location = new System.Drawing.Point(-ClientSize.Width, -ClientSize.Height),
            SizeMode = PictureBoxSizeMode.StretchImage
        };

        var bgPath = ResolveAssetPath("background", "background.png");
        if (File.Exists(bgPath))
        {
            picBackground.Image = System.Drawing.Image.FromFile(bgPath);
        }

        Controls.Add(picBackground);
        picBackground.SendToBack();

        smurf = new SmurfUC
        {
            Size = new System.Drawing.Size(64, 64),
            Location = new System.Drawing.Point(ClientSize.Width / 2 - 32, ClientSize.Height / 2),
            MoveSpeed = 10
        };

        Controls.Add(smurf);
        smurf.BringToFront();

        EnemyUC spider = new EnemyUC(ResolveAssetPath("eneme", "spider.png"), speed: 10, fSpeed: 8)
        {
            Size = new System.Drawing.Size(60, 60),
            Location = new System.Drawing.Point(100, -60)
        };
        activeEnemies.Add(spider);
        Controls.Add(spider);
        spider.BringToFront();
        spider.StartMoving();

        EnemyUC bzzFly = new EnemyUC(ResolveAssetPath("eneme", "buzzfly.png"), speed: 2, fSpeed: 2)
        {
            Size = new System.Drawing.Size(60, 60),
            Location = new System.Drawing.Point(300, -60)
        };
        activeEnemies.Add(bzzFly);
        Controls.Add(bzzFly);
        bzzFly.BringToFront();
        bzzFly.StartMoving();

        UpdateHealthBar();
        UpdateFastBugCount();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left:
                ScrollWorld(-1);
                smurf.SetDirection(SmurfDirection.Left);
                smurf.Left = ClientSize.Width / 2 - smurf.Width / 2;
                return true;
            case Keys.Right:
                ScrollWorld(+1);
                smurf.SetDirection(SmurfDirection.Right);
                smurf.Left = ClientSize.Width / 2 - smurf.Width / 2;
                return true;
            case Keys.Up:
                smurf.MoveUp();
                TryRespawnSmurfAtMapStart();
                return true;
            case Keys.Down:
                smurf.MoveDown();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void ScrollWorld(int direction)
    {
        backgroundOffsetX -= direction * scrollSpeed;
        UpdateBackgroundPosition();

        foreach (var enemy in activeEnemies)
        {
            enemy.Left -= direction * scrollSpeed;
        }

        foreach (var obstacle in activeObstacles)
        {
            obstacle.Left -= direction * scrollSpeed;
        }

        foreach (var item in activeItems)
        {
            item.Left -= direction * scrollSpeed;
        }

        CleanOffScreenEntities();
    }

    private void ScrollBackgroundVertical()
    {
        backgroundOffsetY += verticalScrollSpeed;
        if (backgroundOffsetY >= ClientSize.Height)
        {
            backgroundOffsetY = 0;
        }

        UpdateBackgroundPosition();

        foreach (var obstacle in activeObstacles)
        {
            obstacle.Top += verticalScrollSpeed;
        }

        CleanOffScreenEntities();
    }

    private void UpdateBackgroundPosition()
    {
        picBackground.Location = new System.Drawing.Point(
            backgroundOffsetX - ClientSize.Width,
            backgroundOffsetY - ClientSize.Height);
    }

    private void SpawnRandomEntity(object? sender, EventArgs e)
    {
        int roll = rng.Next(0, 3);

        int spawnX = rng.Next(0, Math.Max(1, ClientSize.Width - 60));
        int hSpeed = rng.Next(2, 6) * (rng.Next(2) == 0 ? 1 : -1);

        if (roll == 0)
        {
            string path = ResolveAssetRelativePath(obstaclePaths[rng.Next(obstaclePaths.Length)]);
            ObstacleUC obs = new ObstacleUC(path, hSpeed: 0, fSpeed: 0)
            {
                Size = new System.Drawing.Size(60, 60),
                Location = new System.Drawing.Point(spawnX, -60)
            };

            activeObstacles.Add(obs);
            Controls.Add(obs);
            obs.BringToFront();
        }
        else if (roll == 1)
        {
            string path = ResolveAssetRelativePath(enemyPaths[rng.Next(enemyPaths.Length)]);
            int speed = path.Contains("buzzfly", StringComparison.OrdinalIgnoreCase) ? rng.Next(8, 12) : 4;

            EnemyUC enemy = new EnemyUC(path, speed, fSpeed: 3)
            {
                Size = new System.Drawing.Size(60, 60),
                Location = new System.Drawing.Point(spawnX, -60)
            };

            activeEnemies.Add(enemy);
            Controls.Add(enemy);
            enemy.BringToFront();
            enemy.StartMoving();
            UpdateFastBugCount();
        }
        else
        {
            ItemType type = itemTypes[rng.Next(itemTypes.Length)];
            ItemUC item = new ItemUC(type, hSpeed, fSpeed: 2)
            {
                Size = new System.Drawing.Size(50, 50),
                Location = new System.Drawing.Point(spawnX, -50)
            };

            activeItems.Add(item);
            Controls.Add(item);
            item.BringToFront();
            item.StartFalling();
        }
    }

    private void CheckCollisions(object? sender, EventArgs e)
    {
        var smurfBounds = new System.Drawing.Rectangle(smurf.Location, smurf.Size);

        if (collisionCooldown > 0)
        {
            collisionCooldown--;
        }

        if (collisionCooldown == 0)
        {
            foreach (EnemyUC enemy in activeEnemies)
            {
                var enemyBounds = new System.Drawing.Rectangle(enemy.Location, enemy.Size);
                if (smurfBounds.IntersectsWith(enemyBounds))
                {
                    ApplyDamage(collisionDamage);
                    collisionCooldown = COOLDOWN_TICKS;
                    break;
                }
            }
        }

        foreach (var item in activeItems.ToList())
        {
            var itemBounds = new System.Drawing.Rectangle(item.Location, item.Size);
            if (smurfBounds.IntersectsWith(itemBounds))
            {
                ApplyItemEffect(item.Type);
                RemoveItem(item);
            }
        }

        CleanOffScreenEntities();
    }

    private void ApplyDamage(int damage)
    {
        smurfHealth -= damage;
        if (smurfHealth < 0)
        {
            smurfHealth = 0;
        }

        if (smurfHealth > smurfMaxHealth)
        {
            smurfHealth = smurfMaxHealth;
        }

        UpdateHealthBar();
        SaveHealthToDatabase(smurfHealth);

        if (smurfHealth == 0)
        {
            GameOver();
        }
    }

    private void ApplyItemEffect(ItemType type)
    {
        switch (type)
        {
            case ItemType.Berry:
                smurfHealth = Math.Min(smurfHealth + 10, smurfMaxHealth);
                break;
            case ItemType.RedPotion:
                smurfHealth = Math.Min(smurfHealth + 25, smurfMaxHealth);
                break;
            case ItemType.BluePotion:
                smurfHealth = Math.Min(smurfHealth + 15, smurfMaxHealth);
                break;
        }

        UpdateHealthBar();
        SaveHealthToDatabase(smurfHealth);
    }

    private void RemoveItem(ItemUC item)
    {
        item.StopFalling();
        Controls.Remove(item);
        activeItems.Remove(item);
        item.Dispose();
    }

    private void TryRespawnSmurfAtMapStart()
    {
        if (smurf.Top > -10)
        {
            return;
        }

        var previousDirection = smurf.CurrentDirection;
        var spawnX = ClientSize.Width / 2 - smurf.Width / 2;

        Controls.Remove(smurf);
        smurf.Dispose();

        smurf = new SmurfUC
        {
            Size = new System.Drawing.Size(64, 64),
            Location = new System.Drawing.Point(spawnX, 9),
            MoveSpeed = 10
        };

        smurf.SetDirection(previousDirection);

        Controls.Add(smurf);
        smurf.BringToFront();
        smurf.Focus();
    }

    private void CleanOffScreenEntities()
    {
        foreach (var obs in activeObstacles.ToList())
        {
            if (obs.IsOffScreen)
            {
                obs.StopFalling();
                Controls.Remove(obs);
                activeObstacles.Remove(obs);
                obs.Dispose();
            }
        }

        foreach (var item in activeItems.ToList())
        {
            if (item.IsOffScreen)
            {
                RemoveItem(item);
            }
        }

        foreach (var enemy in activeEnemies.ToList())
        {
            if (enemy.IsOffScreen)
            {
                enemy.StopMoving();
                Controls.Remove(enemy);
                activeEnemies.Remove(enemy);
                enemy.Dispose();
            }
        }

        UpdateFastBugCount();
    }

    private void UpdateHealthBar()
    {
        progressBarHealth.Maximum = smurfMaxHealth;
        progressBarHealth.Value = Math.Min(progressBarHealth.Maximum, Math.Max(0, smurfHealth));
        lblHealth.Text = $"HP: {smurfHealth} / {smurfMaxHealth}";
    }

    private void UpdateFastBugCount()
    {
        int fastBugs = activeEnemies.Count(enemy => enemy.MoveSpeed >= FastBugSpeedThreshold);
        lblFastBugs.Text = $"Fast bugs: {fastBugs}";
    }

    private void GameOver()
    {
        collisionTimer.Stop();
        spawnTimer.Stop();
        backgroundTimer.Stop();

        foreach (var enemy in activeEnemies)
        {
            enemy.StopMoving();
        }

        foreach (var obstacle in activeObstacles)
        {
            obstacle.StopFalling();
        }

        foreach (var item in activeItems)
        {
            item.StopFalling();
        }

        System.Windows.Forms.MessageBox.Show("Game Over! Le Schtroumpf est KO.", "Fin de partie", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SaveHealthToDatabase(int newHealth)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SmurfGameContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=SmurfGameDb;Trusted_Connection=True;TrustServerCertificate=True;");

        using var context = new SmurfGameContext(optionsBuilder.Options);

        var smurfEntity = context.Smurfs.FirstOrDefault(s => s.Id == currentSmurfId);
        if (smurfEntity != null)
        {
            smurfEntity.Health = Math.Min(smurfEntity.MaxHealth, Math.Max(0, newHealth));
            context.SaveChanges();
        }
    }

    private static string ResolveAssetPath(string folder, string fileName)
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", folder, fileName),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Assets", folder, fileName)),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", folder, fileName)
        };

        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                return path;
            }
        }

        return candidates[0];
    }

    private static string ResolveAssetRelativePath(string relativePath)
    {
        var normalized = relativePath
            .Replace("Assets\\", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("/", "\\");

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", normalized),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Assets", normalized)),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", normalized)
        };

        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                return path;
            }
        }

        return candidates[0];
    }
}

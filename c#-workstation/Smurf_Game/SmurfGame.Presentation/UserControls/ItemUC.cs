using System.IO;
using System.Windows.Forms;

namespace SmurfGame.Presentation.UserControls;

public enum ItemType
{
    Berry,
    RedPotion,
    BluePotion
}

public partial class ItemUC : System.Windows.Forms.UserControl
{
    private int horizontalSpeed = 2;
    private int fallSpeed = 2;
    private readonly System.Windows.Forms.Timer fallTimer;

    public ItemType Type { get; }

    public ItemUC(ItemType type, int hSpeed = 2, int fSpeed = 2)
    {
        InitializeComponent();

        Type = type;
        horizontalSpeed = hSpeed;
        fallSpeed = fSpeed;

        var imagePath = ResolveItemImagePath(type);
        if (File.Exists(imagePath))
        {
            pBItem.Image = System.Drawing.Image.FromFile(imagePath);
        }

        pBItem.SizeMode = PictureBoxSizeMode.StretchImage;
        pBItem.Location = new System.Drawing.Point(0, 0);
        pBItem.Size = Size;

        fallTimer = new System.Windows.Forms.Timer
        {
            Interval = 50
        };
        fallTimer.Tick += FallTimer_Tick;

        TabStop = false;
    }

    public bool IsOffScreen => Parent is not null && Top > Parent.Height;

    public void StartFalling() => fallTimer.Start();

    public void StopFalling() => fallTimer.Stop();

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        pBItem.Location = new System.Drawing.Point(0, 0);
        pBItem.Size = Size;
    }

    private void FallTimer_Tick(object? sender, EventArgs e)
    {
        Top += fallSpeed;
        Left += horizontalSpeed;

        if (Left <= 0)
        {
            horizontalSpeed = Math.Abs(horizontalSpeed);
            Left = 0;
            return;
        }

        if (Parent is null)
        {
            return;
        }

        if (Left + Width >= Parent.Width)
        {
            horizontalSpeed = -Math.Abs(horizontalSpeed);
            Left = Parent.Width - Width;
        }
    }

    private static string ResolveItemImagePath(ItemType type)
    {
        var preferred = type switch
        {
            ItemType.Berry => ResolvePath("items", "berry.png"),
            ItemType.RedPotion => ResolvePath("items", "redpotion.png"),
            _ => ResolvePath("items", "bluepotion.png")
        };

        if (File.Exists(preferred))
        {
            return preferred;
        }

        return type switch
        {
            ItemType.Berry => ResolvePath("obstacles", "obstacle2.png"),
            ItemType.RedPotion => ResolvePath("potions", "red_potion.png"),
            _ => ResolvePath("potions", "blue_potion.png")
        };
    }

    private static string ResolvePath(string folder, string fileName)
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
}

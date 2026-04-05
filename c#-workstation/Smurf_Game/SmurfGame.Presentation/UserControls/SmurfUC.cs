using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SmurfGame.Presentation.UserControls;

public enum SmurfDirection
{
    Front,
    Back,
    Left,
    Right
}

public partial class SmurfUC : System.Windows.Forms.UserControl
{
    private int moveSpeed = 10;
    private SmurfDirection currentDirection = SmurfDirection.Front;

    public SmurfUC()
    {
        InitializeComponent();

        TabStop = true;
        SetStyle(ControlStyles.Selectable, true);

        LoadAssets();
        SyncSizeWithControl();
        SyncPositions();
        ShowDirection(SmurfDirection.Front);

        Focus();
    }

    public int MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    public SmurfDirection CurrentDirection => currentDirection;

    public void SetDirection(SmurfDirection dir) => ShowDirection(dir);

    public void ShowDirection(SmurfDirection direction)
    {
        HideAllPictureBoxes();

        switch (direction)
        {
            case SmurfDirection.Back:
                pBBack.Visible = true;
                break;
            case SmurfDirection.Left:
                pBLeft.Visible = true;
                break;
            case SmurfDirection.Right:
                pBRight.Visible = true;
                break;
            default:
                pBFront.Visible = true;
                break;
        }

        currentDirection = direction;
    }

    public void SyncPositions()
    {
        pBFront.Location = new System.Drawing.Point(0, 0);
        pBBack.Location = new System.Drawing.Point(0, 0);
        pBLeft.Location = new System.Drawing.Point(0, 0);
        pBRight.Location = new System.Drawing.Point(0, 0);
    }

    public void HideAllPictureBoxes()
    {
        pBFront.Visible = false;
        pBBack.Visible = false;
        pBLeft.Visible = false;
        pBRight.Visible = false;
    }

    public void MoveUp()
    {
        HideAllPictureBoxes();
        pBBack.Visible = true;
        pBBack.Top -= moveSpeed;
        Top -= moveSpeed;
        SyncToActiveLocation(pBBack.Location);
        currentDirection = SmurfDirection.Back;
    }

    public void MoveDown()
    {
        HideAllPictureBoxes();
        pBFront.Visible = true;
        pBFront.Top += moveSpeed;
        Top += moveSpeed;
        SyncToActiveLocation(pBFront.Location);
        currentDirection = SmurfDirection.Front;
    }

    public void MoveLeft()
    {
        HideAllPictureBoxes();
        pBLeft.Visible = true;
        pBLeft.Left -= moveSpeed;
        Left -= moveSpeed;
        SyncToActiveLocation(pBLeft.Location);
        currentDirection = SmurfDirection.Left;
    }

    public void MoveRight()
    {
        HideAllPictureBoxes();
        pBRight.Visible = true;
        pBRight.Left += moveSpeed;
        Left += moveSpeed;
        SyncToActiveLocation(pBRight.Location);
        currentDirection = SmurfDirection.Right;
    }

    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        SyncPositions();
    }

    protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
    {
        switch (keyData)
        {
            case System.Windows.Forms.Keys.Up:
                MoveUp();
                return true;
            case System.Windows.Forms.Keys.Down:
                MoveDown();
                return true;
            case System.Windows.Forms.Keys.Left:
                MoveLeft();
                return true;
            case System.Windows.Forms.Keys.Right:
                MoveRight();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        SyncSizeWithControl();
    }

    private void SyncSizeWithControl()
    {
        pBFront.Size = Size;
        pBBack.Size = Size;
        pBLeft.Size = Size;
        pBRight.Size = Size;
    }

    private void SyncToActiveLocation(System.Drawing.Point location)
    {
        pBFront.Location = location;
        pBBack.Location = location;
        pBLeft.Location = location;
        pBRight.Location = location;
    }

    private void LoadAssets()
    {
        pBFront.ImageLocation = ResolveAssetPath("smurf", "front.png");
        pBBack.ImageLocation = ResolveAssetPath("smurf", "back.png");
        pBLeft.ImageLocation = ResolveAssetPath("smurf", "left.png");
        pBRight.ImageLocation = ResolveAssetPath("smurf", "right.png");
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
}

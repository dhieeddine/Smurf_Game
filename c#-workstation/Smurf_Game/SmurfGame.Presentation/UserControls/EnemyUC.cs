using System.IO;
using System.Windows.Forms;

namespace SmurfGame.Presentation.UserControls;

public partial class EnemyUC : System.Windows.Forms.UserControl
{
    private int moveSpeed = 5;
    private int fallSpeed = 2;
    private int movementDirection = 1;
    private readonly System.Windows.Forms.Timer moveTimer;

    public EnemyUC(string imagePath, int speed = 5, int fSpeed = 2)
    {
        InitializeComponent();

        if (File.Exists(imagePath))
        {
            pBEnemy.Image = System.Drawing.Image.FromFile(imagePath);
        }

        pBEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
        pBEnemy.Location = new System.Drawing.Point(0, 0);
        pBEnemy.Size = Size;

        moveSpeed = speed;
        fallSpeed = fSpeed;

        moveTimer = new System.Windows.Forms.Timer
        {
            Interval = 50
        };
        moveTimer.Tick += MoveTimer_Tick;

        TabStop = false;
    }

    public int MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    public bool IsMoving => moveTimer.Enabled;

    public bool IsOffScreen => Parent is not null && Top > Parent.Height;

    public void StartMoving()
    {
        moveTimer.Start();
    }

    public void StopMoving()
    {
        moveTimer.Stop();
    }

    public void ReverseDirection()
    {
        movementDirection *= -1;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        pBEnemy.Location = new System.Drawing.Point(0, 0);
        pBEnemy.Size = Size;
    }

    private void MoveTimer_Tick(object? sender, EventArgs e)
    {
        Top += fallSpeed;
        Left += moveSpeed * movementDirection;

        if (Left <= 0)
        {
            ReverseDirection();
            Left = 0;
            return;
        }

        if (Parent is null)
        {
            return;
        }

        if (Left + Width >= Parent.Width)
        {
            ReverseDirection();
            Left = Parent.Width - Width;
        }
    }
}

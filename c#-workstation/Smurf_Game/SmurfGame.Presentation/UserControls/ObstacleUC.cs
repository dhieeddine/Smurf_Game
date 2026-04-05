using System.IO;
using System.Windows.Forms;

namespace SmurfGame.Presentation.UserControls;

public partial class ObstacleUC : System.Windows.Forms.UserControl
{
    private int horizontalSpeed = 0;
    private int fallSpeed = 3;
    private readonly System.Windows.Forms.Timer fallTimer;

    public ObstacleUC(string imagePath, int hSpeed = 0, int fSpeed = 3)
    {
        InitializeComponent();

        if (File.Exists(imagePath))
        {
            pBObstacle.Image = System.Drawing.Image.FromFile(imagePath);
        }

        pBObstacle.SizeMode = PictureBoxSizeMode.StretchImage;
        pBObstacle.Location = new System.Drawing.Point(0, 0);
        pBObstacle.Size = Size;

        horizontalSpeed = hSpeed;
        fallSpeed = fSpeed;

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
        pBObstacle.Location = new System.Drawing.Point(0, 0);
        pBObstacle.Size = Size;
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
}

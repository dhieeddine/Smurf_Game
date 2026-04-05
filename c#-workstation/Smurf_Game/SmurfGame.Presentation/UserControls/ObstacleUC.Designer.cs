#nullable disable

namespace SmurfGame.Presentation.UserControls;

partial class ObstacleUC
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.PictureBox pBObstacle;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pBObstacle = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)pBObstacle).BeginInit();
        SuspendLayout();
        // 
        // pBObstacle
        // 
        pBObstacle.Location = new System.Drawing.Point(0, 0);
        pBObstacle.Name = "pBObstacle";
        pBObstacle.Size = new System.Drawing.Size(60, 60);
        pBObstacle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBObstacle.TabIndex = 0;
        pBObstacle.TabStop = false;
        // 
        // ObstacleUC
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        Controls.Add(pBObstacle);
        Name = "ObstacleUC";
        Size = new System.Drawing.Size(60, 60);
        ((System.ComponentModel.ISupportInitialize)pBObstacle).EndInit();
        ResumeLayout(false);
    }
}

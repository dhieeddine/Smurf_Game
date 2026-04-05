#nullable disable

namespace SmurfGame.Presentation.UserControls;

partial class EnemyUC
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.PictureBox pBEnemy;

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
        pBEnemy = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)pBEnemy).BeginInit();
        SuspendLayout();
        // 
        // pBEnemy
        // 
        pBEnemy.Location = new System.Drawing.Point(0, 0);
        pBEnemy.Name = "pBEnemy";
        pBEnemy.Size = new System.Drawing.Size(60, 60);
        pBEnemy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBEnemy.TabIndex = 0;
        pBEnemy.TabStop = false;
        // 
        // EnemyUC
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        Controls.Add(pBEnemy);
        Name = "EnemyUC";
        Size = new System.Drawing.Size(60, 60);
        ((System.ComponentModel.ISupportInitialize)pBEnemy).EndInit();
        ResumeLayout(false);
    }
}

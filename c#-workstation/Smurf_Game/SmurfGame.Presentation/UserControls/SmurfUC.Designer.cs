#nullable disable

namespace SmurfGame.Presentation.UserControls;

partial class SmurfUC
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.PictureBox pBFront;
    private System.Windows.Forms.PictureBox pBBack;
    private System.Windows.Forms.PictureBox pBLeft;
    private System.Windows.Forms.PictureBox pBRight;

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
        components = new System.ComponentModel.Container();
        pBFront = new System.Windows.Forms.PictureBox();
        pBBack = new System.Windows.Forms.PictureBox();
        pBLeft = new System.Windows.Forms.PictureBox();
        pBRight = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)pBFront).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pBBack).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pBLeft).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pBRight).BeginInit();
        SuspendLayout();
        // 
        // pBFront
        // 
        pBFront.Location = new System.Drawing.Point(0, 0);
        pBFront.Name = "pBFront";
        pBFront.Size = new System.Drawing.Size(96, 96);
        pBFront.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBFront.TabIndex = 0;
        pBFront.TabStop = false;
        pBFront.Visible = true;
        // 
        // pBBack
        // 
        pBBack.Location = new System.Drawing.Point(0, 0);
        pBBack.Name = "pBBack";
        pBBack.Size = new System.Drawing.Size(96, 96);
        pBBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBBack.TabIndex = 1;
        pBBack.TabStop = false;
        pBBack.Visible = false;
        // 
        // pBLeft
        // 
        pBLeft.Location = new System.Drawing.Point(0, 0);
        pBLeft.Name = "pBLeft";
        pBLeft.Size = new System.Drawing.Size(96, 96);
        pBLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBLeft.TabIndex = 2;
        pBLeft.TabStop = false;
        pBLeft.Visible = false;
        // 
        // pBRight
        // 
        pBRight.Location = new System.Drawing.Point(0, 0);
        pBRight.Name = "pBRight";
        pBRight.Size = new System.Drawing.Size(96, 96);
        pBRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBRight.TabIndex = 3;
        pBRight.TabStop = false;
        pBRight.Visible = false;
        // 
        // SmurfUC
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        Controls.Add(pBRight);
        Controls.Add(pBLeft);
        Controls.Add(pBBack);
        Controls.Add(pBFront);
        Name = "SmurfUC";
        Size = new System.Drawing.Size(96, 96);
        ((System.ComponentModel.ISupportInitialize)pBFront).EndInit();
        ((System.ComponentModel.ISupportInitialize)pBBack).EndInit();
        ((System.ComponentModel.ISupportInitialize)pBLeft).EndInit();
        ((System.ComponentModel.ISupportInitialize)pBRight).EndInit();
        ResumeLayout(false);
    }
}

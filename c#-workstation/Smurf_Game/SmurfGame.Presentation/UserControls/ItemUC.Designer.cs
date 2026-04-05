#nullable disable

namespace SmurfGame.Presentation.UserControls;

partial class ItemUC
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.PictureBox pBItem;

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
        pBItem = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)pBItem).BeginInit();
        SuspendLayout();
        // 
        // pBItem
        // 
        pBItem.Location = new System.Drawing.Point(0, 0);
        pBItem.Name = "pBItem";
        pBItem.Size = new System.Drawing.Size(50, 50);
        pBItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pBItem.TabIndex = 0;
        pBItem.TabStop = false;
        // 
        // ItemUC
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        Controls.Add(pBItem);
        Name = "ItemUC";
        Size = new System.Drawing.Size(50, 50);
        ((System.ComponentModel.ISupportInitialize)pBItem).EndInit();
        ResumeLayout(false);
    }
}

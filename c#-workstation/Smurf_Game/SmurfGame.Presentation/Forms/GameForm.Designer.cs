#nullable disable

namespace SmurfGame.Presentation.Forms;

partial class GameForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.ProgressBar progressBarHealth;
    private System.Windows.Forms.Label lblHealth;
    private System.Windows.Forms.Label lblFastBugs;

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
        progressBarHealth = new System.Windows.Forms.ProgressBar();
        lblHealth = new System.Windows.Forms.Label();
        lblFastBugs = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // progressBarHealth
        // 
        progressBarHealth.Location = new System.Drawing.Point(12, 12);
        progressBarHealth.Name = "progressBarHealth";
        progressBarHealth.Size = new System.Drawing.Size(280, 23);
        progressBarHealth.TabIndex = 0;
        // 
        // lblHealth
        // 
        lblHealth.AutoSize = true;
        lblHealth.Location = new System.Drawing.Point(300, 16);
        lblHealth.Name = "lblHealth";
        lblHealth.Size = new System.Drawing.Size(86, 15);
        lblHealth.TabIndex = 1;
        lblHealth.Text = "HP: 0 / 0";
        // 
        // lblFastBugs
        // 
        lblFastBugs.AutoSize = true;
        lblFastBugs.Location = new System.Drawing.Point(420, 16);
        lblFastBugs.Name = "lblFastBugs";
        lblFastBugs.Size = new System.Drawing.Size(79, 15);
        lblFastBugs.TabIndex = 2;
        lblFastBugs.Text = "Fast bugs: 0";
        // 
        // GameForm
        // 
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        ClientSize = new System.Drawing.Size(1100, 720);
        Controls.Add(lblFastBugs);
        Controls.Add(lblHealth);
        Controls.Add(progressBarHealth);
        Name = "GameForm";
        Text = "Smurf Game Form";
        ResumeLayout(false);
        PerformLayout();
    }
}

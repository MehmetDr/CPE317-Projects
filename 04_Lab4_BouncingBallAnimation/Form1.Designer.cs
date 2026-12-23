#nullable enable

namespace BouncingBallAnimation;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlControls = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private Label lblSpeedTitle = null!;
    private TrackBar trkSpeed = null!;
    private Label lblSpeedValue = null!;
    private System.Windows.Forms.Timer animationTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlControls = new Panel();
        btnStart = new Button();
        btnStop = new Button();
        lblSpeedTitle = new Label();
        trkSpeed = new TrackBar();
        lblSpeedValue = new Label();
        animationTimer = new System.Windows.Forms.Timer(components);
        pnlControls.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkSpeed).BeginInit();
        SuspendLayout();

        // pnlControls
        pnlControls.BackColor = Color.WhiteSmoke;
        pnlControls.Controls.Add(lblSpeedValue);
        pnlControls.Controls.Add(trkSpeed);
        pnlControls.Controls.Add(lblSpeedTitle);
        pnlControls.Controls.Add(btnStop);
        pnlControls.Controls.Add(btnStart);
        pnlControls.Dock = DockStyle.Top;
        pnlControls.Location = new Point(0, 0);
        pnlControls.Name = "pnlControls";
        pnlControls.Size = new Size(760, 56);
        pnlControls.TabIndex = 0;

        // btnStart
        btnStart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnStart.Location = new Point(16, 12);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(88, 32);
        btnStart.TabIndex = 0;
        btnStart.Text = "Start";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += BtnStart_Click;

        // btnStop
        btnStop.Enabled = false;
        btnStop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnStop.Location = new Point(114, 12);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(88, 32);
        btnStop.TabIndex = 1;
        btnStop.Text = "Stop";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += BtnStop_Click;

        // lblSpeedTitle
        lblSpeedTitle.AutoSize = true;
        lblSpeedTitle.Font = new Font("Segoe UI", 10F);
        lblSpeedTitle.Location = new Point(226, 19);
        lblSpeedTitle.Name = "lblSpeedTitle";
        lblSpeedTitle.Size = new Size(49, 19);
        lblSpeedTitle.TabIndex = 2;
        lblSpeedTitle.Text = "Speed:";

        // trkSpeed
        trkSpeed.Location = new Point(280, 10);
        trkSpeed.Maximum = 15;
        trkSpeed.Minimum = 1;
        trkSpeed.Name = "trkSpeed";
        trkSpeed.Size = new Size(180, 45);
        trkSpeed.TabIndex = 3;
        trkSpeed.TickFrequency = 1;
        trkSpeed.Value = 5;
        trkSpeed.Scroll += TrkSpeed_Scroll;

        // lblSpeedValue
        lblSpeedValue.AutoSize = true;
        lblSpeedValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSpeedValue.Location = new Point(468, 19);
        lblSpeedValue.Name = "lblSpeedValue";
        lblSpeedValue.Size = new Size(17, 19);
        lblSpeedValue.TabIndex = 4;
        lblSpeedValue.Text = "5";

        // animationTimer
        animationTimer.Interval = 16;
        animationTimer.Tick += AnimationTimer_Tick;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(760, 500);
        Controls.Add(pnlControls);
        MinimumSize = new Size(420, 300);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab 4 - Bouncing Ball Animation";
        pnlControls.ResumeLayout(false);
        pnlControls.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkSpeed).EndInit();
        ResumeLayout(false);
    }
}

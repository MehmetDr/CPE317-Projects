#nullable enable

namespace GraphicsDrawing;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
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
        animationTimer = new System.Windows.Forms.Timer(components);
        SuspendLayout();

        // animationTimer
        animationTimer.Interval = 20;
        animationTimer.Tick += AnimationTimer_Tick;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab 3 - Graphics Drawing";
        ResumeLayout(false);
    }
}

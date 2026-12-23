using System.Drawing.Drawing2D;

namespace BouncingBallAnimation;

public partial class Form1 : Form
{
    private const int BallSize = 44;
    private int ballX = 120;
    private int ballY = 140;
    private int dirX = 1;
    private int dirY = 1;
    private int speed = 5;

    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        int left = 0;
        int right = Math.Max(left, ClientSize.Width - BallSize);
        int top = pnlControls.Bottom;
        int bottom = Math.Max(top, ClientSize.Height - BallSize);

        ballX += dirX * speed;
        ballY += dirY * speed;

        if (ballX <= left)
        {
            ballX = left;
            dirX = 1;
        }
        else if (ballX >= right)
        {
            ballX = right;
            dirX = -1;
        }

        if (ballY <= top)
        {
            ballY = top;
            dirY = 1;
        }
        else if (ballY >= bottom)
        {
            ballY = bottom;
            dirY = -1;
        }

        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (pnlControls is null)
        {
            return;
        }

        int left = 0;
        int right = Math.Max(left, ClientSize.Width - BallSize);
        int top = pnlControls.Bottom;
        int bottom = Math.Max(top, ClientSize.Height - BallSize);

        ballX = Math.Clamp(ballX, left, right);
        ballY = Math.Clamp(ballY, top, bottom);
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        animationTimer.Start();
        btnStart.Enabled = false;
        btnStop.Enabled = true;
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        animationTimer.Stop();
        btnStart.Enabled = true;
        btnStop.Enabled = false;
    }

    private void TrkSpeed_Scroll(object? sender, EventArgs e)
    {
        speed = trkSpeed.Value;
        lblSpeedValue.Text = speed.ToString();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using SolidBrush ballBrush = new SolidBrush(Color.Crimson);
        using Pen ballOutline = new Pen(Color.DarkRed, 2);

        g.FillEllipse(ballBrush, ballX, ballY, BallSize, BallSize);
        g.DrawEllipse(ballOutline, ballX, ballY, BallSize, BallSize);
    }
}

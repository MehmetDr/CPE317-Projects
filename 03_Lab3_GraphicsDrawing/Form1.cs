using System.Drawing.Drawing2D;

namespace GraphicsDrawing;

public partial class Form1 : Form
{
    private int carX = -120;
    private const int CarSpeed = 4;

    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
        animationTimer.Start();
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        carX += CarSpeed;
        if (carX > ClientSize.Width)
        {
            carX = -120;
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawBackground(g);
        DrawSun(g);
        DrawHouse(g);
        DrawTree(g);
        DrawRoad(g);
        DrawCar(g, carX, 372);
    }

    private void DrawBackground(Graphics g)
    {
        using SolidBrush skyBrush = new SolidBrush(Color.SkyBlue);
        using SolidBrush grassBrush = new SolidBrush(Color.ForestGreen);

        g.FillRectangle(skyBrush, 0, 0, ClientSize.Width, 340);
        g.FillRectangle(grassBrush, 0, 340, ClientSize.Width, ClientSize.Height - 340);
    }

    private void DrawSun(Graphics g)
    {
        int centerX = 685;
        int centerY = 85;
        int radius = 38;

        using Pen rayPen = new Pen(Color.Gold, 4);
        for (int i = 0; i < 12; i++)
        {
            double angle = i * (Math.PI / 6.0);
            int x1 = centerX + (int)(Math.Cos(angle) * (radius + 6));
            int y1 = centerY + (int)(Math.Sin(angle) * (radius + 6));
            int x2 = centerX + (int)(Math.Cos(angle) * (radius + 22));
            int y2 = centerY + (int)(Math.Sin(angle) * (radius + 22));
            g.DrawLine(rayPen, x1, y1, x2, y2);
        }

        using SolidBrush sunBrush = new SolidBrush(Color.Yellow);
        using Pen sunOutline = new Pen(Color.Orange, 2);
        g.FillEllipse(sunBrush, centerX - radius, centerY - radius, radius * 2, radius * 2);
        g.DrawEllipse(sunOutline, centerX - radius, centerY - radius, radius * 2, radius * 2);
    }

    private void DrawHouse(Graphics g)
    {
        // Walls
        using SolidBrush wallBrush = new SolidBrush(Color.AntiqueWhite);
        using Pen outlinePen = new Pen(Color.SaddleBrown, 2);
        g.FillRectangle(wallBrush, 140, 220, 200, 125);
        g.DrawRectangle(outlinePen, 140, 220, 200, 125);

        // Roof
        Point[] roofPoints =
        {
            new Point(120, 220),
            new Point(240, 130),
            new Point(360, 220)
        };
        using SolidBrush roofBrush = new SolidBrush(Color.Firebrick);
        g.FillPolygon(roofBrush, roofPoints);
        g.DrawPolygon(outlinePen, roofPoints);

        // Door
        using SolidBrush doorBrush = new SolidBrush(Color.Sienna);
        g.FillRectangle(doorBrush, 220, 275, 42, 70);
        g.DrawRectangle(outlinePen, 220, 275, 42, 70);

        using SolidBrush knobBrush = new SolidBrush(Color.Gold);
        g.FillEllipse(knobBrush, 250, 308, 7, 7);

        // Windows
        using SolidBrush windowBrush = new SolidBrush(Color.LightCyan);
        using Pen windowPen = new Pen(Color.DarkSlateGray, 2);
        g.FillRectangle(windowBrush, 162, 248, 42, 40);
        g.DrawRectangle(windowPen, 162, 248, 42, 40);
        g.DrawLine(windowPen, 183, 248, 183, 288);
        g.DrawLine(windowPen, 162, 268, 204, 268);

        g.FillRectangle(windowBrush, 276, 248, 42, 40);
        g.DrawRectangle(windowPen, 276, 248, 42, 40);
        g.DrawLine(windowPen, 297, 248, 297, 288);
        g.DrawLine(windowPen, 276, 268, 318, 268);
    }

    private void DrawTree(Graphics g)
    {
        // Trunk
        using SolidBrush trunkBrush = new SolidBrush(Color.SaddleBrown);
        g.FillRectangle(trunkBrush, 520, 255, 32, 92);

        // Foliage
        using SolidBrush leafBrush = new SolidBrush(Color.DarkGreen);
        using SolidBrush highlightBrush = new SolidBrush(Color.Green);
        g.FillEllipse(leafBrush, 470, 175, 132, 100);
        g.FillEllipse(highlightBrush, 492, 150, 88, 78);
    }

    private void DrawRoad(Graphics g)
    {
        using SolidBrush roadBrush = new SolidBrush(Color.DimGray);
        g.FillRectangle(roadBrush, 0, 375, ClientSize.Width, 95);

        using Pen edgePen = new Pen(Color.White, 3);
        g.DrawLine(edgePen, 0, 378, ClientSize.Width, 378);
        g.DrawLine(edgePen, 0, 467, ClientSize.Width, 467);

        using Pen dashPen = new Pen(Color.Gold, 4);
        dashPen.DashPattern = new float[] { 8f, 6f };
        g.DrawLine(dashPen, 0, 422, ClientSize.Width, 422);
    }

    private void DrawCar(Graphics g, int x, int y)
    {
        // Car body
        using SolidBrush bodyBrush = new SolidBrush(Color.Crimson);
        using Pen outlinePen = new Pen(Color.DarkRed, 2);
        g.FillRectangle(bodyBrush, x, y + 18, 110, 30);
        g.DrawRectangle(outlinePen, x, y + 18, 110, 30);

        // Cabin
        g.FillRectangle(bodyBrush, x + 22, y - 4, 62, 24);
        g.DrawRectangle(outlinePen, x + 22, y - 4, 62, 24);

        // Windows
        using SolidBrush glassBrush = new SolidBrush(Color.LightBlue);
        g.FillRectangle(glassBrush, x + 28, y + 1, 22, 16);
        g.FillRectangle(glassBrush, x + 56, y + 1, 22, 16);

        // Headlight
        using SolidBrush lightBrush = new SolidBrush(Color.Yellow);
        g.FillEllipse(lightBrush, x + 100, y + 24, 9, 10);

        // Wheels
        using SolidBrush tireBrush = new SolidBrush(Color.Black);
        using SolidBrush rimBrush = new SolidBrush(Color.LightGray);
        g.FillEllipse(tireBrush, x + 14, y + 38, 24, 24);
        g.FillEllipse(rimBrush, x + 20, y + 44, 12, 12);

        g.FillEllipse(tireBrush, x + 72, y + 38, 24, 24);
        g.FillEllipse(rimBrush, x + 78, y + 44, 12, 12);
    }
}

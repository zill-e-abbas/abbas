using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentRegistration.Controls;

public sealed class GradientHeader : Control
{
    public GradientHeader()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        BackColor = Color.FromArgb(49, 46, 129);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = ClientRectangle;
        using var background = new LinearGradientBrush(
            bounds,
            Color.FromArgb(49, 46, 129),
            Color.FromArgb(13, 148, 136),
            LinearGradientMode.Horizontal);
        graphics.FillRectangle(background, bounds);

        using var glow = new SolidBrush(Color.FromArgb(32, 255, 255, 255));
        graphics.FillEllipse(glow, new Rectangle(Width - 190, -90, 280, 280));
        graphics.FillEllipse(glow, new Rectangle(Width - 340, 70, 190, 190));

        using var titleFont = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
        using var subtitleFont = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        using var subtitleBrush = new SolidBrush(Color.FromArgb(224, 242, 254));
        graphics.DrawString("STUDENT REGISTRATION", titleFont, Brushes.White, 30, 24);
        graphics.DrawString("Admission details • validation • local records", subtitleFont, subtitleBrush, 32, 72);

        var badgeBounds = new Rectangle(Width - 180, 36, 140, 42);
        using var badgePath = GdiPlusDraw.RoundRect(badgeBounds, 21);
        using var badgeBrush = new SolidBrush(Color.FromArgb(45, 255, 255, 255));
        graphics.FillPath(badgeBrush, badgePath);
        using var badgeFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        using var badgeFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        graphics.DrawString("GDI+ THEME", badgeFont, Brushes.White, badgeBounds, badgeFormat);
    }
}

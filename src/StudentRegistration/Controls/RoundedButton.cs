using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentRegistration.Controls;

public sealed class RoundedButton : Button
{
    private readonly Color _backgroundColor;
    private bool _hovered;
    private bool _pressed;

    public RoundedButton(string text, Color backgroundColor)
    {
        Text = text;
        _backgroundColor = backgroundColor;
        ForeColor = Color.White;
        BackColor = backgroundColor;
        Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Size = new Size(150, 38);
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        _pressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _pressed = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressed = false;
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
        var color = Enabled ? _backgroundColor : Color.FromArgb(148, 163, 184);
        if (Enabled && _pressed)
        {
            color = ControlPaint.Dark(color, 0.15F);
        }
        else if (Enabled && _hovered)
        {
            color = ControlPaint.Light(color, 0.12F);
        }

        using var path = GdiPlusDraw.RoundRect(bounds, Math.Min(12, bounds.Height / 2));
        using var brush = new SolidBrush(color);
        graphics.FillPath(brush, path);
        using var textBrush = new SolidBrush(Enabled ? ForeColor : Color.FromArgb(241, 245, 249));
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
        graphics.DrawString(Text, Font, textBrush, bounds, format);
    }
}

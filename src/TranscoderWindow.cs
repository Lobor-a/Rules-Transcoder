using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

sealed class TranscoderWindow : Form
{
    private static readonly Color Canvas = Color.FromArgb(237, 232, 218);
    private static readonly Color Frame = Color.FromArgb(12, 35, 113);
    private const int TopCornerRadius = 9;
    private readonly Button maximize;

    public TranscoderWindow()
    {
        var transcoder = new Transcoder();
        Text = "转码器";
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(typeof(TranscoderWindow).Assembly.Location);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(354, 558);
        MinimumSize = new Size(270, 365);
        Font = new Font("SimSun", 12F);
        BackColor = Frame;
        Padding = new Padding(4, 3, 4, 4);

        var titlebar = new Panel { Dock = DockStyle.Top, Height = 39, Padding = new Padding(5, 4, 4, 5) };
        titlebar.Paint += delegate(object sender, PaintEventArgs e)
        {
            var colors = ContainsFocus ? new[] { Color.FromArgb(34, 77, 188), Color.FromArgb(99, 160, 255),
                Color.FromArgb(24, 99, 234), Color.FromArgb(24, 66, 189), Color.FromArgb(17, 60, 184), Color.FromArgb(15, 42, 123) }
                : new[] { Color.FromArgb(37, 73, 138), Color.FromArgb(120, 154, 225), Color.FromArgb(68, 117, 212),
                    Color.FromArgb(44, 85, 178), Color.FromArgb(44, 78, 163), Color.FromArgb(21, 48, 113) };
            FillGradient(e.Graphics, titlebar.ClientRectangle, colors, new[] { 0f, .12f, .29f, .56f, .9f, 1f });
            using (var line = new Pen(Color.FromArgb(169, 198, 252)))
                e.Graphics.DrawLine(line, 0, titlebar.Height - 1, titlebar.Width, titlebar.Height - 1);
        };
        var emblem = new Panel { Dock = DockStyle.Left, Width = 27, BackColor = Color.Transparent };
        emblem.Paint += delegate(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawIcon(Icon, new Rectangle(0, (emblem.Height - 24) / 2, 24, 24));
        };
        var caption = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, AccessibleName = Text };
        caption.Paint += delegate(object sender, PaintEventArgs e)
        {
            const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            var shadow = caption.ClientRectangle;
            shadow.Offset(1, 1);
            TextRenderer.DrawText(e.Graphics, Text, Font, shadow, Color.FromArgb(12, 26, 85), flags);
            TextRenderer.DrawText(e.Graphics, Text, Font, caption.ClientRectangle, Color.White, flags);
        };
        var windowButtons = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 96, BackColor = Color.Transparent,
            FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Margin = Padding.Empty };
        windowButtons.Controls.Add(CaptionButton("×", "关闭", delegate { Close(); }));
        maximize = CaptionButton("□", "最大化", delegate { ToggleMaximize(); });
        windowButtons.Controls.Add(maximize);
        windowButtons.Controls.Add(CaptionButton("−", "最小化", delegate { WindowState = FormWindowState.Minimized; }));
        titlebar.Controls.Add(caption);
        titlebar.Controls.Add(emblem);
        titlebar.Controls.Add(windowButtons);
        foreach (Control dragSurface in new Control[] { titlebar, emblem, caption })
        {
            dragSurface.MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left && e.Clicks == 1 && WindowState == FormWindowState.Normal)
                {
                    ReleaseCapture();
                    SendMessage(Handle, 0x00A1, new IntPtr(2), IntPtr.Zero);
                }
            };
            dragSurface.DoubleClick += delegate { ToggleMaximize(); };
        }

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Canvas,
            Padding = new Padding(10, 8, 16, 22), Margin = Padding.Empty };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        var input = AddEditor(root, 0, "打字:", false);
        var output = AddEditor(root, 1, "结果:", true);
        input.MaxLength = 0;
        var statusEdge = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(5, 1, 3, 2) };
        statusEdge.Paint += delegate(object sender, PaintEventArgs e) { DrawInset(e.Graphics, statusEdge.ClientRectangle, false); };
        var status = new Label { Text = "码表:  " + transcoder.Count + " 字", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        statusEdge.Controls.Add(status);
        root.Controls.Add(statusEdge, 0, 2);
        Controls.Add(root);
        Controls.Add(titlebar);
        Activated += delegate { titlebar.Invalidate(true); };
        Deactivate += delegate { titlebar.Invalidate(true); };
        Shown += delegate { SetFrameShape(); };
        Resize += delegate { SetFrameShape(); };

        input.TextChanged += delegate { output.Text = transcoder.Convert(input.Text); };
        ActiveControl = input;
    }

    private TextBox AddEditor(TableLayoutPanel root, int row, string caption, bool readOnly)
    {
        var section = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 13) };
        var label = new Label { Text = caption, Dock = DockStyle.Top, Height = 23, TextAlign = ContentAlignment.TopLeft };
        var paper = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(5, 5, 3, 3) };
        paper.Paint += delegate(object sender, PaintEventArgs e) { DrawInset(e.Graphics, paper.ClientRectangle, true); };
        var editor = new Editor { Multiline = true, Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
            BackColor = Color.White, ForeColor = Color.Black, ReadOnly = readOnly, AccessibleName = caption.TrimEnd(':') };
        paper.Controls.Add(editor);
        section.Controls.Add(paper);
        section.Controls.Add(label);
        root.Controls.Add(section, 0, row);
        return editor;
    }

    private static void DrawInset(Graphics drawing, Rectangle bounds, bool paper)
    {
        int right = bounds.Width - 1;
        int bottom = bounds.Height - 1;
        if (right < 2 || bottom < 2) return;
        using (var shadow = new Pen(paper ? Color.FromArgb(52, 48, 41) : Color.FromArgb(150, 142, 124)))
        {
            drawing.DrawLine(shadow, 0, 0, right - 1, 0);
            drawing.DrawLine(shadow, 0, 0, 0, bottom - 1);
        }
        if (paper)
        {
            drawing.DrawLine(Pens.Black, 1, 1, right - 1, 1);
            drawing.DrawLine(Pens.Black, 1, 1, 1, bottom - 1);
        }
        using (var light = new Pen(Color.FromArgb(255, 252, 242)))
        {
            drawing.DrawLine(light, right, 0, right, bottom);
            drawing.DrawLine(light, 0, bottom, right, bottom);
        }
    }

    private static void FillGradient(Graphics drawing, Rectangle bounds, Color[] colors, float[] positions)
    {
        if (bounds.Width < 1 || bounds.Height < 1) return;
        using (var brush = new LinearGradientBrush(bounds, colors[0], colors[colors.Length - 1], LinearGradientMode.Vertical))
        {
            brush.InterpolationColors = new ColorBlend { Colors = colors, Positions = positions };
            drawing.FillRectangle(brush, bounds);
        }
    }

    private static Button CaptionButton(string glyph, string name, EventHandler action)
    {
        var button = new RetroCaptionButton { Text = glyph, AccessibleName = name, TabStop = false, Size = new Size(29, 29),
            Margin = new Padding(2, 0, 0, 0), BackColor = Color.Transparent, FlatStyle = FlatStyle.Flat };
        button.Click += action;
        return button;
    }

    private sealed class RetroCaptionButton : Button
    {
        private bool hover;
        private bool pressed;

        public RetroCaptionButton() { SetStyle(ControlStyles.SupportsTransparentBackColor, true); }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnMouseCaptureChanged(EventArgs e) { pressed = false; Invalidate(); base.OnMouseCaptureChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            int right = Width - 2;
            int bottom = Height - 2;
            var outline = new[] { new Point(3, 1), new Point(right - 2, 1), new Point(right, 3), new Point(right, bottom - 2),
                new Point(right - 2, bottom), new Point(3, bottom), new Point(1, bottom - 2), new Point(1, 3) };
            bool close = Text == "×";
            Color top = close ? Color.FromArgb(255, 177, 100) : Color.FromArgb(140, 191, 255);
            Color middle = close ? Color.FromArgb(217, 92, 46) : Color.FromArgb(62, 130, 231);
            Color lower = close ? Color.FromArgb(147, 44, 22) : Color.FromArgb(27, 69, 171);
            if (hover) middle = ControlPaint.Light(middle, .18f);
            var face = new Rectangle(1, 1, right, bottom);
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(outline);
                GraphicsState saved = e.Graphics.Save();
                e.Graphics.SetClip(path, CombineMode.Intersect);
                FillGradient(e.Graphics, face, pressed ? new[] { lower, middle, top } : new[] { top, middle, lower }, new[] { 0f, .38f, 1f });
                e.Graphics.Restore(saved);
            }
            using (var edge = new Pen(Color.FromArgb(240, 246, 255))) e.Graphics.DrawPolygon(edge, outline);
            using (var bevel = new Pen(close ? Color.FromArgb(255, 201, 143) : Color.FromArgb(183, 217, 255)))
            {
                e.Graphics.DrawLine(bevel, 4, 2, right - 3, 2);
                e.Graphics.DrawLine(bevel, 2, 4, 2, bottom - 3);
            }
            e.Graphics.TranslateTransform(Width / 2 + (pressed ? 1 : 0), Height / 2 + (pressed ? 1 : 0));
            using (var glyph = new Pen(Color.FromArgb(255, 253, 242), 2f))
            {
                if (close) { e.Graphics.DrawLine(glyph, -4, -4, 4, 4); e.Graphics.DrawLine(glyph, 4, -4, -4, 4); }
                else if (Text == "−") e.Graphics.DrawLine(glyph, -5, 4, 5, 4);
                else if (Text == "▣") { e.Graphics.DrawRectangle(glyph, -2, -6, 7, 7); e.Graphics.DrawRectangle(glyph, -5, -2, 7, 7); }
                else { e.Graphics.DrawRectangle(glyph, -5, -4, 10, 9); e.Graphics.DrawLine(glyph, -5, -2, 5, -2); }
            }
        }
    }

    private void SetFrameShape()
    {
        int diameter = TopCornerRadius * 2;
        if (Width < diameter || Height < diameter || WindowState == FormWindowState.Minimized) return;
        Region previous = Region;
        if (WindowState == FormWindowState.Maximized) Region = null;
        else
        {
            using (var outline = new GraphicsPath())
            {
                outline.AddArc(0, 0, diameter, diameter, 180, 90);
                outline.AddArc(Width - diameter, 0, diameter, diameter, 270, 90);
                outline.AddLine(Width, TopCornerRadius, Width, Height);
                outline.AddLine(Width, Height, 0, Height);
                outline.CloseFigure();
                Region = new Region(outline);
            }
        }
        if (previous != null) previous.Dispose();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (WindowState == FormWindowState.Maximized || Width < TopCornerRadius * 2 || Height < TopCornerRadius * 2) return;
        const int inset = 2;
        const int diameter = (TopCornerRadius - inset) * 2;
        int right = Width - inset - 1;
        int bottom = Height - inset - 1;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var bright = new Pen(Color.FromArgb(83, 136, 247)))
        using (var deep = new Pen(Color.FromArgb(36, 81, 201)))
        {
            e.Graphics.DrawArc(bright, inset, inset, diameter, diameter, 180, 90);
            e.Graphics.DrawLine(bright, inset, TopCornerRadius, inset, bottom);
            e.Graphics.DrawLine(bright, TopCornerRadius, inset, right - diameter / 2, inset);
            e.Graphics.DrawArc(deep, right - diameter, inset, diameter, diameter, 270, 90);
            e.Graphics.DrawLine(deep, right, TopCornerRadius, right, bottom);
            e.Graphics.DrawLine(deep, right, bottom, inset, bottom);
        }
    }

    private void ToggleMaximize()
    {
        if (WindowState == FormWindowState.Maximized) WindowState = FormWindowState.Normal;
        else
        {
            MaximizedBounds = Screen.FromControl(this).WorkingArea;
            WindowState = FormWindowState.Maximized;
        }
        maximize.Text = WindowState == FormWindowState.Maximized ? "▣" : "□";
        maximize.AccessibleName = WindowState == FormWindowState.Maximized ? "还原窗口" : "最大化";
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr first, IntPtr second);

    protected override void WndProc(ref Message message)
    {
        base.WndProc(ref message);
        if (message.Msg != 0x0084 || WindowState != FormWindowState.Normal || message.Result.ToInt32() != 1) return;
        Point cursor = PointToClient(Cursor.Position);
        bool top = cursor.Y <= 3;
        bool bottom = cursor.Y >= ClientSize.Height - 4;
        bool left = cursor.X <= 3;
        bool right = cursor.X >= ClientSize.Width - 4;
        if (top || bottom) message.Result = new IntPtr(top ? (left ? 13 : right ? 14 : 12) : (left ? 16 : right ? 17 : 15));
        else if (left || right) message.Result = new IntPtr(left ? 10 : 11);
    }

    private sealed class Editor : TextBox
    {
        protected override void WndProc(ref Message message)
        {
            if (message.Msg != 0x007B) base.WndProc(ref message);
        }
    }
}

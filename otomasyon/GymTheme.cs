using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace otomasyon
{
    public static class GymTheme
    {
        public static readonly Color Orange = Color.FromArgb(255, 122, 26);
        public static readonly Color OrangeHover = Color.FromArgb(60, 255, 122, 26);
        public static readonly Color Black = Color.FromArgb(8, 8, 8);
        public static readonly Color Dark = Color.FromArgb(24, 24, 24);

        // Arka plan resmini programın çalıştığı klasörden yükler.
        // Resim yoksa arka plan düz siyah kalır, program hata vermez.
        public static void ApplyBackground(Form f, string path)
        {
            f.BackColor = Black;
            try
            {
                string full = Path.Combine(Application.StartupPath, path);
                if (File.Exists(full))
                {
                    f.BackgroundImage = Image.FromFile(full);
                    f.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { }
        }
    }

    // Turuncu çerçeveli yuvarlak butonlar
    public class RoundedButton : Button
    {
        private bool _hover;
        public int Radius { get; set; } = 14;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = GymTheme.Black;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            var g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Color.FromArgb(255, Parent.BackColor) : GymTheme.Black);

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = RoundedRect(rect, Radius))
            using (var fill = new SolidBrush(_hover ? Color.FromArgb(45, 30, 15) : GymTheme.Black))
            using (var pen = new Pen(GymTheme.Orange, 2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}

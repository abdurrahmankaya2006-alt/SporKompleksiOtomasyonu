using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace otomasyon
{
    // Açılış ekranı: logo ve ilerleme çubuğu gösterirken veritabanını gerçekten hazırlar.
    public class FrmSplash : Form
    {
        // Açılış başarılı olduysa true (veritabanı hazırsa)
        public static bool Basarili { get; private set; }

        private readonly Timer _zamanlayici;
        private readonly Label _lblDurum, _lblYuzde;
        private readonly Rectangle _cubuk = new Rectangle(90, 300, 460, 10);
        private double _ilerleme = 0;
        private bool _veritabaniHazir = false;
        private int _bitisSayaci = 0;

        public FrmSplash()
        {
            Basarili = false;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            ClientSize = new Size(640, 380);
            BackColor = Color.FromArgb(8, 8, 8);
            DoubleBuffered = true;
            Opacity = 0;

            // Logo (logo.png varsa daire içinde gösterilir)
            bool logoVar = false;
            try
            {
                string logoYolu = Path.Combine(Application.StartupPath, "logo.png");
                if (File.Exists(logoYolu))
                {
                    var logo = new PictureBox
                    {
                        Image = Image.FromFile(logoYolu),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.Transparent,
                        Bounds = new Rectangle((ClientSize.Width - 120) / 2, 24, 120, 120)
                    };
                    using (var yol = new GraphicsPath())
                    {
                        yol.AddEllipse(0, 0, 120, 120);
                        logo.Region = new Region(yol);
                    }
                    Controls.Add(logo);
                    logoVar = true;
                }
            }
            catch { }

            int kayma = logoVar ? 0 : -60; // logo yoksa yazılar biraz yukarı alınır

            Controls.Add(new Label
            {
                Text = "TORA GYM",
                ForeColor = GymTheme.Orange,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 38F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 160 + kayma, ClientSize.Width, 72)
            });

            _lblDurum = new Label
            {
                Text = "Başlatılıyor...",
                ForeColor = Color.LightGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 262, ClientSize.Width, 26)
            };
            Controls.Add(_lblDurum);

            _lblYuzde = new Label
            {
                Text = "%0",
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 316, ClientSize.Width, 22)
            };
            Controls.Add(_lblYuzde);

            Controls.Add(new Label
            {
                Text = "Spor Kompleksi Otomasyonu",
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 348, ClientSize.Width, 20)
            });

            _zamanlayici = new Timer { Interval = 35 };
            _zamanlayici.Tick += Tik;
            Shown += (s, e) => _zamanlayici.Start();
        }

        private void Tik(object sender, EventArgs e)
        {
            if (Opacity < 1) Opacity = Math.Min(1.0, Opacity + 0.12);

            // 1. adım: veritabanını gerçekten hazırla
            if (!_veritabaniHazir)
            {
                _lblDurum.Text = "Veritabanı hazırlanıyor...";
                _lblDurum.Refresh();
                try
                {
                    Veritabani.Hazirla();
                    _veritabaniHazir = true;
                }
                catch (Exception ex)
                {
                    _zamanlayici.Stop();
                    MessageBox.Show(
                        "Veritabanı açılamadı:" + Environment.NewLine + ex.Message,
                        "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Basarili = false;
                    Close();
                }
                return;
            }

            // 2. adım: ilerleme çubuğu
            _ilerleme += 2.0;
            if (_ilerleme < 35) _lblDurum.Text = "Üyelik ve ödeme verileri yükleniyor...";
            else if (_ilerleme < 70) _lblDurum.Text = "Modüller hazırlanıyor...";
            else if (_ilerleme < 100) _lblDurum.Text = "Yönetim paneli hazırlanıyor...";
            else
            {
                _ilerleme = 100;
                _lblDurum.Text = "Hazır";
                _bitisSayaci++;
                if (_bitisSayaci >= 8)
                {
                    _zamanlayici.Stop();
                    Basarili = true;
                    Close();
                    return;
                }
            }

            _lblYuzde.Text = "%" + (int)_ilerleme;
            Invalidate(new Rectangle(_cubuk.X - 2, _cubuk.Y - 2, _cubuk.Width + 4, _cubuk.Height + 4));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var cerceve = new Pen(GymTheme.Orange, 2))
            {
                g.DrawRectangle(cerceve, 1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            }
            using (var iz = new SolidBrush(Color.FromArgb(45, 45, 45)))
            {
                g.FillRectangle(iz, _cubuk);
            }

            int dolu = (int)(_cubuk.Width * _ilerleme / 100.0);
            if (dolu > 0)
            {
                using (var dolgu = new SolidBrush(GymTheme.Orange))
                {
                    g.FillRectangle(dolgu, _cubuk.X, _cubuk.Y, dolu, _cubuk.Height);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _zamanlayici != null) _zamanlayici.Dispose();
            base.Dispose(disposing);
        }
    }
}

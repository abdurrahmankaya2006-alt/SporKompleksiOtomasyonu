using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Antrenör paneli: antrenör yalnızca kendi üyeleriyle ilgili ekranlara ulaşır.
    public class FrmAntrenorPaneli : Form
    {
        private readonly string _kullanici;
        private Label lblHosgeldin, lblSaat, lblUye, lblAktif, lblBiten, lblDers;
        private Timer saatTimer;

        public FrmAntrenorPaneli(string kullanici)
        {
            _kullanici = kullanici;

            Text = "TORA GYM - Antrenör Paneli";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            string ad = _kullanici;
            DataTable a = Veritabani.Sorgula("SELECT AdSoyad FROM Antrenorler WHERE AntrenorId=@a",
                new SQLiteParameter("@a", Oturum.AntrenorId));
            if (a.Rows.Count > 0) ad = a.Rows[0][0].ToString();

            lblHosgeldin = new Label
            {
                Text = "Antrenör Paneli  |  Hoş geldiniz, " + ad,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(20, 12, 560, 36)
            };
            Controls.Add(lblHosgeldin);

            lblSaat = new Label
            {
                ForeColor = GymTheme.Orange,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(ClientSize.Width - 270, 12, 250, 36)
            };
            Controls.Add(lblSaat);

            saatTimer = new Timer { Interval = 1000 };
            saatTimer.Tick += (s, e) => lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
            saatTimer.Start();
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");

            lblUye = Kart(32, 58, "Üyelerim");
            lblAktif = Kart(267, 58, "Aktif Üyeliği Olan");
            lblBiten = Kart(502, 58, "7 Gün İçinde Bitecek");
            lblDers = Kart(737, 58, "Haftalık Derslerim");

            var menu = new Panel
            {
                Bounds = new Rectangle(20, 150, 945, 315),
                BackColor = Color.FromArgb(235, 0, 0, 0)
            };
            menu.Paint += (s, e) =>
                e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, menu.Width - 3, menu.Height - 3);
            Controls.Add(menu);

            Tus(menu, "Üyelerim", 0, 0, (s, e) => FormAc(new FrmUyelerim()));
            Tus(menu, "Antrenman Programı", 1, 0, (s, e) => FormAc(new FrmProgram()));
            Tus(menu, "Ölçüm / BMI", 2, 0, (s, e) => FormAc(new FrmOlcum()));
            Tus(menu, "Üye Profili", 0, 1, (s, e) => FormAc(new FrmUyeProfili()));
            Tus(menu, "Ders Kaydı", 1, 1, (s, e) => FormAc(new FrmDersKaydi()));
            Tus(menu, "Çıkış", 2, 1, (s, e) => Close());

            KartlariYenile();
        }

        private Label Kart(int x, int y, string baslik)
        {
            var p = new Panel { Bounds = new Rectangle(x, y, 215, 70), BackColor = Color.FromArgb(200, 0, 0, 0) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);

            var deger = new Label
            {
                Text = "0",
                ForeColor = GymTheme.Orange,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 4, p.Width, 38)
            };
            var aciklama = new Label
            {
                Text = baslik,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 42, p.Width, 22)
            };
            p.Controls.Add(deger);
            p.Controls.Add(aciklama);
            Controls.Add(p);
            return deger;
        }

        private void Tus(Panel kap, string metin, int sutun, int satir, EventHandler tiklama)
        {
            var b = new RoundedButton
            {
                Text = metin,
                Bounds = new Rectangle(15 + sutun * 315, 15 + satir * 150, 295, 130),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            b.Click += tiklama;
            kap.Controls.Add(b);
        }

        private void FormAc(Form f)
        {
            using (f)
            {
                f.ShowDialog(this);
            }
            KartlariYenile();
        }

        private static string Sayi(string sql, params SQLiteParameter[] p)
        {
            return Convert.ToString(Veritabani.Sorgula(sql, p).Rows[0][0]);
        }

        private void KartlariYenile()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string yedi = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            int id = Oturum.AntrenorId;

            try
            {
                lblUye.Text = Sayi("SELECT COUNT(*) FROM UyeAntrenorler WHERE AntrenorId=@a",
                    new SQLiteParameter("@a", id));

                lblAktif.Text = Sayi(
                    @"SELECT COUNT(DISTINCT ua.UyeId) FROM UyeAntrenorler ua
                      INNER JOIN Uyelikler k ON k.UyeId = ua.UyeId
                      WHERE ua.AntrenorId=@a AND k.Baslangic <= @b AND k.Bitis >= @b",
                    new SQLiteParameter("@a", id), new SQLiteParameter("@b", bugun));

                lblBiten.Text = Sayi(
                    @"SELECT COUNT(*) FROM (
                          SELECT MAX(k.Bitis) AS Son FROM UyeAntrenorler ua
                          INNER JOIN Uyelikler k ON k.UyeId = ua.UyeId
                          WHERE ua.AntrenorId=@a GROUP BY ua.UyeId)
                      WHERE Son >= @b AND Son <= @y",
                    new SQLiteParameter("@a", id), new SQLiteParameter("@b", bugun), new SQLiteParameter("@y", yedi));

                lblDers.Text = Sayi("SELECT COUNT(*) FROM Dersler WHERE AntrenorId=@a",
                    new SQLiteParameter("@a", id));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet bilgileri okunamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (saatTimer != null) saatTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}

using System;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Yönetici paneli: üstte özet kartları, altta tüm modüllerin menü düğmeleri.
    public class FrmAdmin : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private readonly string _kullanici;
        private Label lblHosgeldin, lblSaat;
        private Label lblToplamUye, lblAktif, lblBiten, lblGelir;
        private Timer saatTimer;

        public FrmAdmin(string kullanici)
        {
            _kullanici = kullanici;

            Text = "TORA GYM - Yönetim Paneli";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            // ---- Üst bilgi şeridi ----
            lblHosgeldin = new Label
            {
                Text = "Hoş geldiniz, " + _kullanici + " (Yönetici)",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(20, 15, 450, 36)
            };
            Controls.Add(lblHosgeldin);

            lblSaat = new Label
            {
                ForeColor = GymTheme.Orange,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(ClientSize.Width - 270, 15, 250, 36)
            };
            Controls.Add(lblSaat);

            saatTimer = new Timer { Interval = 1000 };
            saatTimer.Tick += (s, e) => lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
            saatTimer.Start();
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");

            Controls.Add(new Label
            {
                Text = "YÖNETİM PANELİ",
                ForeColor = GymTheme.Orange,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(292, 62, 400, 46)
            });

            // ---- Özet kartları ----
            lblToplamUye = Kart(32, 122, "Toplam Üye");
            lblAktif = Kart(267, 122, "Aktif Üyelik");
            lblBiten = Kart(502, 122, "7 Gün İçinde Bitecek");
            lblGelir = Kart(737, 122, "Bugünkü Gelir");

            // ---- Menü düğmeleri (koyu bir panelin içinde) ----
            var menu = new Panel
            {
                Bounds = new Rectangle(20, 250, 945, 340),
                BackColor = Color.FromArgb(235, 0, 0, 0)
            };
            menu.Paint += (s, e) =>
                e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, menu.Width - 3, menu.Height - 3);
            Controls.Add(menu);

            Tus(menu, "Üye Ekle", 0, 0, (s, e) => FormAc(new FrmUyeEkle()));
            Tus(menu, "Üye Güncelle / Sil", 1, 0, (s, e) => FormAc(new FrmUyeGuncelle()));
            Tus(menu, "Üye Listesi", 2, 0, (s, e) => FormAc(new FrmUyeListesi()));
            Tus(menu, "Ödeme", 3, 0, (s, e) => FormAc(new FrmOdeme()));

            Tus(menu, "Yoklama", 0, 1, (s, e) => FormAc(new FrmYoklama()));
            Tus(menu, "Mini Shop", 1, 1, (s, e) => FormAc(new FrmMiniShop()));
            Tus(menu, "Antrenörler", 2, 1, (s, e) => FormAc(new FrmAntrenorler()));
            Tus(menu, "Ölçüm / BMI", 3, 1, (s, e) => FormAc(new FrmOlcum()));

            Tus(menu, "Ürün / Stok", 0, 2, (s, e) => FormAc(new FrmUrunler()));
            Tus(menu, "Antrenman Programı", 1, 2, (s, e) => FormAc(new FrmProgram()));
            Tus(menu, "Ders Programı", 2, 2, (s, e) => FormAc(new FrmDersler()));
            Tus(menu, "Ders Kaydı", 0, 3, (s, e) => FormAc(new FrmDersKaydi()));
            Tus(menu, "Paket Yönetimi", 1, 3, (s, e) => FormAc(new FrmPaketler()));
            Tus(menu, "Raporlar", 3, 2, (s, e) => FormAc(new FrmRaporlar()));

            Tus(menu, "Çıkış", 3, 3, (s, e) => Close());

            KartlariYenile();
        }

        // ---------------- Kart ve düğme yardımcıları ----------------
        private Label Kart(int x, int y, string baslik)
        {
            var p = new Panel { Bounds = new Rectangle(x, y, 215, 110), BackColor = Color.FromArgb(200, 0, 0, 0) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);

            var deger = new Label
            {
                Text = "0",
                ForeColor = GymTheme.Orange,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 14, p.Width, 56)
            };
            var aciklama = new Label
            {
                Text = baslik,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 72, p.Width, 28)
            };
            p.Controls.Add(deger);
            p.Controls.Add(aciklama);
            Controls.Add(p);
            return deger;
        }

        private void Tus(Panel kap, string metin, int sutun, int satir, EventHandler tiklama)
        {
            int x = 12 + sutun * (215 + 20);
            int y = 14 + satir * 80;
            var b = new RoundedButton
            {
                Text = metin,
                Bounds = new Rectangle(x, y, 215, 70),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };
            b.Click += tiklama;
            kap.Controls.Add(b);
        }

        // ---------------- İş mantığı ----------------
        private void FormAc(Form f)
        {
            using (f)
            {
                f.ShowDialog(this);
            }
            KartlariYenile(); // ödeme alındıysa ya da üye eklendiyse sayılar güncellensin
        }

        private void Yakinda(string ad)
        {
            MessageBox.Show(ad + " modülü yakında eklenecek.", "TORA GYM",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Sayi(string sql, params SQLiteParameter[] p)
        {
            return Convert.ToString(Veritabani.Sorgula(sql, p).Rows[0][0]);
        }

        private void KartlariYenile()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string yediGun = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            try
            {
                lblToplamUye.Text = Sayi("SELECT COUNT(*) FROM Uyeler");

                lblAktif.Text = Sayi(
                    "SELECT COUNT(DISTINCT UyeId) FROM Uyelikler WHERE Baslangic <= @b AND Bitis >= @b",
                    new SQLiteParameter("@b", bugun));

                lblBiten.Text = Sayi(
                    "SELECT COUNT(*) FROM (SELECT MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) " +
                    "WHERE Son >= @b AND Son <= @y",
                    new SQLiteParameter("@b", bugun),
                    new SQLiteParameter("@y", yediGun));

                decimal gelir = Convert.ToDecimal(Veritabani.Sorgula(
                    "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE substr(Tarih, 1, 10) = @b",
                    new SQLiteParameter("@b", bugun)).Rows[0][0]);
                gelir += Convert.ToDecimal(Veritabani.Sorgula(
                    "SELECT IFNULL(SUM(Toplam), 0) FROM Satislar WHERE substr(Tarih, 1, 10) = @b",
                    new SQLiteParameter("@b", bugun)).Rows[0][0]);
                lblGelir.Text = gelir.ToString("N0", TR) + " ₺";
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

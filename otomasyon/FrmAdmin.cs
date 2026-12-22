using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Yönetici paneli: özet kartları, son 7 günün gelir grafiği ve tüm modüllerin menü düğmeleri.
    public class FrmAdmin : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private class GunVeri
        {
            public DateTime Gun;
            public double Tutar;
        }

        private readonly string _kullanici;
        private Label lblHosgeldin, lblSaat;
        private Label lblToplamUye, lblAktif, lblBiten, lblGelir;
        private Panel pnlGrafik;
        private readonly List<GunVeri> _gunler = new List<GunVeri>();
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
                Text = "Yönetim Paneli  |  Hoş geldiniz, " + _kullanici,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(20, 12, 520, 36)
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

            // ---- Özet kartları ----
            lblToplamUye = Kart(32, 58, "Toplam Üye");
            lblAktif = Kart(267, 58, "Aktif Üyelik");
            lblBiten = Kart(502, 58, "7 Gün İçinde Bitecek");
            lblGelir = Kart(737, 58, "Bugünkü Gelir");

            // ---- Gelir grafiği ----
            pnlGrafik = new Panel
            {
                Bounds = new Rectangle(32, 136, 920, 118),
                BackColor = Color.FromArgb(200, 0, 0, 0)
            };
            pnlGrafik.Paint += GrafikCiz;
            Controls.Add(pnlGrafik);

            // ---- Menü düğmeleri (koyu bir panelin içinde) ----
            var menu = new Panel
            {
                Bounds = new Rectangle(20, 262, 945, 340),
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
            Tus(menu, "Raporlar", 3, 2, (s, e) => FormAc(new FrmRaporlar()));

            Tus(menu, "Ders Kaydı", 0, 3, (s, e) => FormAc(new FrmDersKaydi()));
            Tus(menu, "Paket Yönetimi", 1, 3, (s, e) => FormAc(new FrmPaketler()));
            Tus(menu, "Üye Profili", 2, 3, (s, e) => FormAc(new FrmUyeProfili()));
            Tus(menu, "Çıkış", 3, 3, (s, e) => Close());

            Yenile();
        }

        // ---------------- Kart ve düğme yardımcıları ----------------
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
            Yenile(); // ödeme alındıysa ya da üye eklendiyse sayılar ve grafik güncellensin
        }

        private void Yenile()
        {
            KartlariYenile();
            GrafigiYenile();
        }

        private static string Sayi(string sql, params SQLiteParameter[] p)
        {
            return Convert.ToString(Veritabani.Sorgula(sql, p).Rows[0][0]);
        }

        private static string Tarih(DateTime t)
        {
            return t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private void KartlariYenile()
        {
            string bugun = Tarih(DateTime.Today);
            string yediGun = Tarih(DateTime.Today.AddDays(7));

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

        // Son 7 günün günlük gelirini (üyelik ödemeleri + ürün satışları) hazırlar.
        private void GrafigiYenile()
        {
            _gunler.Clear();
            var gunluk = new Dictionary<string, double>();

            try
            {
                DataTable t = Veritabani.Sorgula(
                    @"SELECT Gun, SUM(Tutar) AS Toplam
                      FROM (
                          SELECT substr(Tarih, 1, 10) AS Gun, Tutar FROM Odemeler
                          WHERE substr(Tarih, 1, 10) BETWEEN @bas AND @bit
                          UNION ALL
                          SELECT substr(Tarih, 1, 10) AS Gun, Toplam AS Tutar FROM Satislar
                          WHERE substr(Tarih, 1, 10) BETWEEN @bas AND @bit
                      )
                      GROUP BY Gun",
                    new SQLiteParameter("@bas", Tarih(DateTime.Today.AddDays(-6))),
                    new SQLiteParameter("@bit", Tarih(DateTime.Today)));

                foreach (DataRow r in t.Rows)
                {
                    gunluk[Convert.ToString(r["Gun"])] = Convert.ToDouble(r["Toplam"]);
                }
            }
            catch (Exception)
            {
                // Grafik çizilemezse panel boş kalır, program çalışmaya devam eder.
            }

            for (int i = 6; i >= 0; i--)
            {
                DateTime gun = DateTime.Today.AddDays(-i);
                double tutar;
                if (!gunluk.TryGetValue(Tarih(gun), out tutar)) tutar = 0;
                _gunler.Add(new GunVeri { Gun = gun, Tutar = tutar });
            }
            pnlGrafik.Invalidate();
        }

        private void GrafikCiz(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlGrafik.Width;
            int h = pnlGrafik.Height;

            using (var cerceve = new Pen(GymTheme.Orange, 2))
            using (var baslikFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var kucukFont = new Font("Segoe UI", 8.5F))
            using (var ortala = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawRectangle(cerceve, 1, 1, w - 3, h - 3);
                g.DrawString("Son 7 günün geliri (üyelik + ürün satışı)", baslikFont, Brushes.White, 12, 6);

                if (_gunler.Count == 0) return;

                double max = 0;
                foreach (GunVeri gv in _gunler)
                {
                    if (gv.Tutar > max) max = gv.Tutar;
                }

                if (max <= 0)
                {
                    TextRenderer.DrawText(g, "Son 7 günde gelir kaydı yok.", kucukFont,
                        new Rectangle(0, 20, w, h - 20), Color.LightGray,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    return;
                }

                float sol = 20, sag = w - 20, ust = 34, alt = h - 24;
                float yuva = (sag - sol) / _gunler.Count;
                float cubukGenislik = yuva * 0.5f;
                float azamiYukseklik = alt - ust - 14;

                using (var cubukFircasi = new SolidBrush(GymTheme.Orange))
                using (var bugunFircasi = new SolidBrush(Color.FromArgb(255, 170, 90)))
                {
                    for (int i = 0; i < _gunler.Count; i++)
                    {
                        GunVeri gv = _gunler[i];
                        float x = sol + i * yuva;
                        float yukseklik = (float)(gv.Tutar / max) * azamiYukseklik;
                        float cubukX = x + (yuva - cubukGenislik) / 2;
                        float cubukY = alt - yukseklik;

                        if (gv.Tutar > 0)
                        {
                            g.FillRectangle(gv.Gun.Date == DateTime.Today ? bugunFircasi : cubukFircasi,
                                cubukX, cubukY, cubukGenislik, yukseklik);
                            g.DrawString(gv.Tutar.ToString("N0", TR) + " ₺", kucukFont, Brushes.White,
                                new RectangleF(x, cubukY - 16, yuva, 16), ortala);
                        }

                        g.DrawString(gv.Gun.ToString("dd.MM ddd", TR), kucukFont, Brushes.LightGray,
                            new RectangleF(x, alt + 4, yuva, 16), ortala);
                    }

                    using (var eksen = new Pen(Color.FromArgb(90, 90, 90), 1f))
                    {
                        g.DrawLine(eksen, sol, alt, sag, alt);
                    }
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (saatTimer != null) saatTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}

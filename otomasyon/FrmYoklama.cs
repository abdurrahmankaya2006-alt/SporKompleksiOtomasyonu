using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Yoklama (giriş kaydı): üyeyi bulur, üyeliği geçerliyse bugünkü girişini kaydeder.
    public class FrmYoklama : Form
    {
        private TextBox txtUyeNo, txtAd;
        private Panel pnlDurum;
        private Label lblDurum, lblDetay, lblBilgi, lblSayi;
        private DataGridView grid;
        private int _uyeId = -1;
        private bool _aktif;
        private Color _durumRenk = Color.Gray;

        public FrmYoklama()
        {
            Text = "TORA GYM - Yoklama";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            Temizle();
            BugunkuGirisleriYukle();
        }

        // ---------------- Sol panel: üye arama ve durum ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "YOKLAMA (GİRİŞ KAYDI)",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 12, p.Width, 38)
            });

            p.Controls.Add(MakeLabel("Üye No / Ad", 62));
            txtUyeNo = MakeTextBox(86, 250);
            txtUyeNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UyeAra(); }
            };
            p.Controls.Add(txtUyeNo);

            var btnAra = new RoundedButton { Text = "Üye Ara", Bounds = new Rectangle(295, 84, 115, 34) };
            btnAra.BackColor = p.BackColor;
            btnAra.Click += (s, e) => UyeAra();
            p.Controls.Add(btnAra);

            p.Controls.Add(MakeLabel("Ad Soyad", 130));
            txtAd = MakeTextBox(154, 380);
            txtAd.ReadOnly = true;
            p.Controls.Add(txtAd);

            // Üyelik durumu kutusu
            pnlDurum = new Panel { Bounds = new Rectangle(30, 208, 380, 150), BackColor = Color.FromArgb(30, 30, 30) };
            pnlDurum.Paint += (s, e) =>
                e.Graphics.DrawRectangle(new Pen(_durumRenk, 3), 1, 1, pnlDurum.Width - 3, pnlDurum.Height - 3);
            p.Controls.Add(pnlDurum);

            lblDurum = new Label
            {
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(0, 12, pnlDurum.Width, 48)
            };
            pnlDurum.Controls.Add(lblDurum);

            lblDetay = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(10, 66, pnlDurum.Width - 20, 78)
            };
            pnlDurum.Controls.Add(lblDetay);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 372, 400, 40)
            };
            p.Controls.Add(lblBilgi);
        }

        // ---------------- Sağ panel: bugünkü girişler ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "BUGÜNKÜ GİRİŞLER",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 12, p.Width, 38)
            });

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 62, p.Width - 30, 395),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = GymTheme.Dark,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(60, 60, 60),
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = GymTheme.Black;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = GymTheme.Orange;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GymTheme.Black;
            grid.DefaultCellStyle.BackColor = GymTheme.Dark;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.Columns.Add("saat", "Saat");
            grid.Columns.Add("uye", "Üye");
            grid.Columns.Add("bitis", "Üyelik Bitişi");
            p.Controls.Add(grid);

            lblSayi = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 468, p.Width - 30, 36)
            };
            p.Controls.Add(lblSayi);
        }

        // ---------------- Alt buton şeridi ----------------
        private void BuildBottomBar()
        {
            var alt = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = GymTheme.Black,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(10)
            };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            alt.Controls.Add(new Label(), 0, 0); // boşluk

            var btnKaydet = new RoundedButton { Text = "Giriş Kaydet", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnKaydet.Click += (s, e) => GirisKaydet();
            var btnTemizle = new RoundedButton { Text = "Temizle", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnTemizle.Click += (s, e) => Temizle();
            var btnKapat = new RoundedButton { Text = "Kapat", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnKapat.Click += (s, e) => Close();

            alt.Controls.Add(btnKaydet, 1, 0);
            alt.Controls.Add(btnTemizle, 2, 0);
            alt.Controls.Add(btnKapat, 3, 0);
            Controls.Add(alt);
        }

        // ---------------- İş mantığı ----------------
        private void UyeAra()
        {
            lblBilgi.Text = "";
            _uyeId = -1;
            _aktif = false;
            txtAd.Clear();
            Durum("Üye bulunamadı", Color.Gray, "");

            string giris = txtUyeNo.Text.Trim();
            if (giris == "")
            {
                Durum("Üye aranmadı", Color.Gray, "Üye numarası veya adı yazıp 'Üye Ara'ya basın.");
                lblBilgi.Text = "Üye numarası veya ad girin.";
                return;
            }

            DataTable bulunan;
            int no;
            if (int.TryParse(giris, out no))
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE UyeId=@id",
                    new SQLiteParameter("@id", no));
            }
            else
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE AdSoyad LIKE @ad ORDER BY AdSoyad",
                    new SQLiteParameter("@ad", "%" + giris + "%"));
            }

            if (bulunan.Rows.Count == 0)
            {
                lblBilgi.Text = "Üye bulunamadı.";
                return;
            }
            if (bulunan.Rows.Count > 1)
            {
                Durum("Birden fazla üye", Color.Gray, "Adı tamamlayın ya da üye numarası girin.");
                lblBilgi.Text = bulunan.Rows.Count + " üye bulundu.";
                return;
            }

            _uyeId = Convert.ToInt32(bulunan.Rows[0]["UyeId"]);
            txtAd.Text = bulunan.Rows[0]["AdSoyad"].ToString();
            txtUyeNo.Text = _uyeId.ToString();
            DurumGoster();
        }

        private void DurumGoster()
        {
            string ay = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            string ayGiris = Convert.ToString(Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Yoklamalar WHERE UyeId=@id AND substr(GirisZamani, 1, 7) = @ay",
                new SQLiteParameter("@id", _uyeId),
                new SQLiteParameter("@ay", ay)).Rows[0][0]);

            string sonGirisMetin = "-";
            DataTable sonGiris = Veritabani.Sorgula(
                "SELECT MAX(GirisZamani) FROM Yoklamalar WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            if (sonGiris.Rows[0][0] != DBNull.Value)
            {
                DateTime sg;
                if (DateTime.TryParseExact(Convert.ToString(sonGiris.Rows[0][0]), "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out sg))
                {
                    sonGirisMetin = sg.ToString("dd.MM.yyyy HH:mm");
                }
            }

            string ortak = "Bu ay: " + ayGiris + " giriş" + Environment.NewLine + "Son giriş: " + sonGirisMetin;

            DataTable son = Veritabani.Sorgula(
                "SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));

            DateTime bitis = DateTime.MinValue;
            bool varMi = son.Rows[0][0] != DBNull.Value &&
                         DateTime.TryParseExact(Convert.ToString(son.Rows[0][0]), "yyyy-MM-dd",
                             CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis);

            if (!varMi)
            {
                _aktif = false;
                Durum("ÜYELİĞİ YOK", Color.IndianRed,
                    "Henüz ödeme alınmamış." + Environment.NewLine + ortak);
                return;
            }

            int kalan = (bitis - DateTime.Today).Days;
            if (kalan >= 0)
            {
                _aktif = true;
                Durum("ÜYELİK AKTİF", Color.LightGreen,
                    "Bitiş: " + bitis.ToString("dd.MM.yyyy") + "  (kalan " + kalan + " gün)" +
                    Environment.NewLine + ortak);
            }
            else
            {
                _aktif = false;
                Durum("ÜYELİK BİTMİŞ", Color.IndianRed,
                    "Bitiş: " + bitis.ToString("dd.MM.yyyy") + "  (" + (-kalan) + " gün önce)" +
                    Environment.NewLine + ortak);
            }
        }

        private void Durum(string baslik, Color renk, string detay)
        {
            lblDurum.Text = baslik;
            lblDurum.ForeColor = renk;
            lblDetay.Text = detay;
            _durumRenk = renk;
            pnlDurum.Invalidate();
        }

        private void GirisKaydet()
        {
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }

            if (!_aktif)
            {
                MessageBox.Show(
                    "Bu üyenin üyeliği bitmiş ya da hiç yok." + Environment.NewLine +
                    "Giriş kaydedilemez, önce ödeme alınmalı.",
                    "Üyelik Geçersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            try
            {
                DataTable ayniGun = Veritabani.Sorgula(
                    "SELECT GirisZamani FROM Yoklamalar WHERE UyeId=@id AND substr(GirisZamani, 1, 10) = @b " +
                    "ORDER BY YoklamaId DESC LIMIT 1",
                    new SQLiteParameter("@id", _uyeId),
                    new SQLiteParameter("@b", bugun));

                if (ayniGun.Rows.Count > 0)
                {
                    string saat = Convert.ToString(ayniGun.Rows[0][0]);
                    saat = saat.Length >= 16 ? saat.Substring(11, 5) : saat;
                    MessageBox.Show(
                        txtAd.Text + " bugün saat " + saat + "'te zaten giriş yapmış.",
                        "Tekrar Giriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                Veritabani.Calistir(
                    "INSERT INTO Yoklamalar (UyeId, GirisZamani) VALUES (@u, @z)",
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@z", simdi));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ad = txtAd.Text;
            MessageBox.Show(ad + " için giriş kaydedildi. İyi antrenmanlar!", "Giriş Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            BugunkuGirisleriYukle();
        }

        private void BugunkuGirisleriYukle()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            DataTable t = Veritabani.Sorgula(
                @"SELECT substr(y.GirisZamani, 12, 5) AS Saat, u.AdSoyad AS Uye,
                         (SELECT MAX(k.Bitis) FROM Uyelikler k WHERE k.UyeId = u.UyeId) AS Bitis
                  FROM Yoklamalar y
                  INNER JOIN Uyeler u ON u.UyeId = y.UyeId
                  WHERE substr(y.GirisZamani, 1, 10) = @b
                  ORDER BY y.YoklamaId DESC",
                new SQLiteParameter("@b", bugun));

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                string bitisMetin = "-";
                DateTime b;
                if (r["Bitis"] != DBNull.Value &&
                    DateTime.TryParseExact(Convert.ToString(r["Bitis"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out b))
                {
                    bitisMetin = b.ToString("dd.MM.yyyy");
                }
                grid.Rows.Add(r["Saat"].ToString(), r["Uye"].ToString(), bitisMetin);
            }
            grid.ClearSelection();
            lblSayi.Text = "Bugün giren üye: " + t.Rows.Count;
        }

        private void Temizle()
        {
            txtUyeNo.Clear();
            txtAd.Clear();
            _uyeId = -1;
            _aktif = false;
            lblBilgi.Text = "";
            Durum("Üye aranmadı", Color.LightGray, "Üye numarası veya adı yazıp 'Üye Ara'ya basın.");
            txtUyeNo.Focus();
        }

        // ---------------- Yardımcılar ----------------
        private Label MakeLabel(string text, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Bounds = new Rectangle(32, y, 300, 22)
            };
        }

        private TextBox MakeTextBox(int y, int width)
        {
            return new TextBox
            {
                Bounds = new Rectangle(30, y, width, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}

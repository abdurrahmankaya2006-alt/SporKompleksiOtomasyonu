using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    public class FrmOdeme : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private class Paket
        {
            public int Id;
            public string Ad;
            public int SureAy;
            public decimal Fiyat;
            public override string ToString() { return Ad + "  -  " + Fiyat.ToString("N2", TR) + " ₺"; }
        }

        private TextBox txtUyeNo, txtAd;
        private ComboBox cmbPaket, cmbTur;
        private NumericUpDown nudIndirim;
        private Label lblToplam, lblBilgi, lblKasa, lblUyelik;
        private DataGridView grid;
        private int _uyeId = -1;
        private decimal _kasa;

        public FrmOdeme()
        {
            Text = "TORA GYM - Ödeme";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            BugunkuOdemeleriYukle();
            Hesapla();
        }

        // ---------------- Sol panel: ödeme formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÖDEME AL",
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

            p.Controls.Add(MakeLabel("Üyelik Paketi", 198));
            cmbPaket = MakeCombo(222);
            PaketleriYukle();
            cmbPaket.SelectedIndexChanged += (s, e) => Hesapla();
            p.Controls.Add(cmbPaket);

            p.Controls.Add(MakeLabel("Ödeme Türü", 266));
            cmbTur = MakeCombo(290);
            cmbTur.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale / EFT" });
            cmbTur.SelectedIndex = 0;
            p.Controls.Add(cmbTur);

            p.Controls.Add(MakeLabel("İndirim (%)", 334));
            nudIndirim = new NumericUpDown
            {
                Bounds = new Rectangle(30, 358, 120, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 0,
                Maximum = 100,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudIndirim.ValueChanged += (s, e) => Hesapla();
            p.Controls.Add(nudIndirim);

            lblUyelik = new Label
            {
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 396, 400, 26)
            };
            p.Controls.Add(lblUyelik);

            lblToplam = new Label
            {
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 424, 400, 50)
            };
            p.Controls.Add(lblToplam);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 480, 400, 30)
            };
            p.Controls.Add(lblBilgi);
        }

        // ---------------- Sağ panel: bugünkü ödemeler ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "BUGÜNKÜ ÖDEMELER",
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
            grid.Columns.Add("paket", "Paket");
            grid.Columns.Add("tur", "Tür");
            grid.Columns.Add("tutar", "Tutar");
            p.Controls.Add(grid);

            lblKasa = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 468, p.Width - 30, 36)
            };
            p.Controls.Add(lblKasa);
            KasaGuncelle();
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

            var btnAl = new RoundedButton { Text = "Ödemeyi Al", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnAl.Click += (s, e) => OdemeAl();
            var btnTemizle = new RoundedButton { Text = "Temizle", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnTemizle.Click += (s, e) => Temizle();
            var btnKapat = new RoundedButton { Text = "Kapat", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnKapat.Click += (s, e) => Close();

            alt.Controls.Add(btnAl, 1, 0);
            alt.Controls.Add(btnTemizle, 2, 0);
            alt.Controls.Add(btnKapat, 3, 0);
            Controls.Add(alt);
        }

        // ---------------- Veritabanı işleri ----------------
        private void PaketleriYukle()
        {
            DataTable t = Veritabani.Sorgula("SELECT PaketId, Ad, SureAy, Fiyat FROM Paketler WHERE IFNULL(Aktif, 1) = 1 ORDER BY SureAy");
            foreach (DataRow r in t.Rows)
            {
                cmbPaket.Items.Add(new Paket
                {
                    Id = Convert.ToInt32(r["PaketId"]),
                    Ad = r["Ad"].ToString(),
                    SureAy = Convert.ToInt32(r["SureAy"]),
                    Fiyat = Convert.ToDecimal(r["Fiyat"])
                });
            }
            if (cmbPaket.Items.Count > 0) cmbPaket.SelectedIndex = 0;
        }

        private void UyeAra()
        {
            lblBilgi.Text = "";
            lblUyelik.Text = "";
            _uyeId = -1;
            txtAd.Clear();

            string giris = txtUyeNo.Text.Trim();
            if (giris == "")
            {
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
                lblBilgi.Text = bulunan.Rows.Count + " üye bulundu, adı tamamlayın ya da üye numarası girin.";
                return;
            }

            _uyeId = Convert.ToInt32(bulunan.Rows[0]["UyeId"]);
            txtAd.Text = bulunan.Rows[0]["AdSoyad"].ToString();
            txtUyeNo.Text = _uyeId.ToString();
            UyelikBilgisiGoster();
        }

        private void UyelikBilgisiGoster()
        {
            DataTable son = Veritabani.Sorgula(
                "SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));

            if (son.Rows.Count == 0 || son.Rows[0][0] == DBNull.Value)
            {
                lblUyelik.ForeColor = Color.LightGray;
                lblUyelik.Text = "Henüz üyeliği yok.";
                return;
            }

            DateTime bitis;
            if (DateTime.TryParseExact(Convert.ToString(son.Rows[0][0]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
            {
                bool aktif = bitis >= DateTime.Today;
                lblUyelik.ForeColor = aktif ? Color.LightGreen : Color.IndianRed;
                lblUyelik.Text = (aktif ? "Üyelik bitişi: " : "Üyelik bitti: ") + bitis.ToString("dd.MM.yyyy");
            }
        }

        private decimal ToplamTutar()
        {
            var paket = cmbPaket.SelectedItem as Paket;
            if (paket == null) return 0m;
            decimal indirim = nudIndirim.Value;
            return Math.Round(paket.Fiyat * (100m - indirim) / 100m, 2);
        }

        private void Hesapla()
        {
            if (lblToplam == null || nudIndirim == null) return;
            lblToplam.Text = "Toplam: " + ToplamTutar().ToString("N2", TR) + " ₺";
        }

        private void OdemeAl()
        {
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }
            var paket = cmbPaket.SelectedItem as Paket;
            if (paket == null || cmbTur.SelectedItem == null)
            {
                lblBilgi.Text = "Paket ve ödeme türü seçiniz.";
                return;
            }

            decimal tutar = ToplamTutar();
            string ad = txtAd.Text;
            DateTime bitis;

            try
            {
                string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                Veritabani.Calistir(
                    "INSERT INTO Odemeler (UyeId, Tarih, Tutar, PaketAd, OdemeTuru, IndirimYuzde) " +
                    "VALUES (@u, @t, @tu, @p, @tur, @i)",
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@t", simdi),
                    new SQLiteParameter("@tu", (double)tutar),
                    new SQLiteParameter("@p", paket.Ad),
                    new SQLiteParameter("@tur", cmbTur.SelectedItem.ToString()),
                    new SQLiteParameter("@i", (double)nudIndirim.Value));

                // Üyelik süresi: aktif üyeliği varsa bitişinden itibaren uzar, yoksa bugünden başlar.
                DateTime baslangic = DateTime.Today;
                DataTable son = Veritabani.Sorgula(
                    "SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id",
                    new SQLiteParameter("@id", _uyeId));
                if (son.Rows.Count > 0 && son.Rows[0][0] != DBNull.Value)
                {
                    DateTime mevcutBitis;
                    if (DateTime.TryParseExact(Convert.ToString(son.Rows[0][0]), "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out mevcutBitis)
                        && mevcutBitis >= DateTime.Today)
                    {
                        baslangic = mevcutBitis;
                    }
                }
                bitis = baslangic.AddMonths(paket.SureAy);

                Veritabani.Calistir(
                    "INSERT INTO Uyelikler (UyeId, PaketId, Baslangic, Bitis) VALUES (@u, @p, @b, @bt)",
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@p", paket.Id),
                    new SQLiteParameter("@b", baslangic.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                    new SQLiteParameter("@bt", bitis.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                ad + " için " + tutar.ToString("N2", TR) + " ₺ ödeme alındı." + Environment.NewLine +
                "Üyelik bitişi: " + bitis.ToString("dd.MM.yyyy"),
                "Ödeme Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            BugunkuOdemeleriYukle();
        }

        private void BugunkuOdemeleriYukle()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            DataTable t = Veritabani.Sorgula(
                @"SELECT substr(o.Tarih, 12, 5) AS Saat, u.AdSoyad AS Uye,
                         IFNULL(o.PaketAd, '-') AS Paket, IFNULL(o.OdemeTuru, '-') AS Tur,
                         o.Tutar AS Tutar
                  FROM Odemeler o
                  INNER JOIN Uyeler u ON u.UyeId = o.UyeId
                  WHERE substr(o.Tarih, 1, 10) = @bugun
                  ORDER BY o.OdemeId DESC",
                new SQLiteParameter("@bugun", bugun));

            grid.Rows.Clear();
            decimal kasa = 0m;
            foreach (DataRow r in t.Rows)
            {
                decimal tutar = Convert.ToDecimal(r["Tutar"]);
                kasa += tutar;
                grid.Rows.Add(r["Saat"].ToString(), r["Uye"].ToString(), r["Paket"].ToString(),
                              r["Tur"].ToString(), tutar.ToString("N2", TR) + " ₺");
            }
            grid.ClearSelection();
            _kasa = kasa;
            KasaGuncelle();
        }

        private void KasaGuncelle()
        {
            lblKasa.Text = "Kasa Toplamı: " + _kasa.ToString("N2", TR) + " ₺";
        }

        private void Temizle()
        {
            txtUyeNo.Clear();
            txtAd.Clear();
            _uyeId = -1;
            if (cmbPaket.Items.Count > 0) cmbPaket.SelectedIndex = 0;
            cmbTur.SelectedIndex = 0;
            nudIndirim.Value = 0;
            lblBilgi.Text = "";
            lblUyelik.Text = "";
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

        private ComboBox MakeCombo(int y)
        {
            return new ComboBox
            {
                Bounds = new Rectangle(30, y, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }
    }
}

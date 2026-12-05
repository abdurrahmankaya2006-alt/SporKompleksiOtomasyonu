using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Mini Shop: salon içi ürün satışı (su, protein tozu, kreatin...). Satış yapılınca stok otomatik düşer.
    public class FrmMiniShop : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");
        private const int KritikStok = 5;

        private class Urun
        {
            public int Id;
            public string Ad;
            public decimal Fiyat;
            public int Stok;
            public override string ToString()
            {
                return Ad + "  -  " + Fiyat.ToString("N2", TR) + " ₺  (stok " + Stok + ")";
            }
        }

        private ComboBox cmbUrun, cmbTur;
        private NumericUpDown nudAdet;
        private Label lblToplam, lblBilgi, lblKritik, lblGunluk;
        private DataGridView grid;

        public FrmMiniShop()
        {
            Text = "TORA GYM - Mini Shop";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            UrunleriYukle();
            BugunkuSatislariYukle();
            KritikStokGuncelle();
            Hesapla();
        }

        // ---------------- Sol panel: satış formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "SATIŞ YAP",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 12, p.Width, 38)
            });

            p.Controls.Add(MakeLabel("Ürün", 62));
            cmbUrun = MakeCombo(86);
            cmbUrun.SelectedIndexChanged += (s, e) => Hesapla();
            p.Controls.Add(cmbUrun);

            p.Controls.Add(MakeLabel("Adet", 130));
            nudAdet = new NumericUpDown
            {
                Bounds = new Rectangle(30, 154, 120, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudAdet.ValueChanged += (s, e) => Hesapla();
            p.Controls.Add(nudAdet);

            p.Controls.Add(MakeLabel("Ödeme Türü", 198));
            cmbTur = MakeCombo(222);
            cmbTur.Items.AddRange(new object[] { "Nakit", "Kredi Kartı" });
            cmbTur.SelectedIndex = 0;
            p.Controls.Add(cmbTur);

            lblToplam = new Label
            {
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 280, 400, 55)
            };
            p.Controls.Add(lblToplam);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 340, 400, 28)
            };
            p.Controls.Add(lblBilgi);

            lblKritik = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 385, 400, 115)
            };
            p.Controls.Add(lblKritik);
        }

        // ---------------- Sağ panel: bugünkü satışlar ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "BUGÜNKÜ SATIŞLAR",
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
            grid.Columns.Add("urun", "Ürün");
            grid.Columns.Add("adet", "Adet");
            grid.Columns.Add("tur", "Tür");
            grid.Columns.Add("tutar", "Tutar");
            p.Controls.Add(grid);

            lblGunluk = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 468, p.Width - 30, 36)
            };
            p.Controls.Add(lblGunluk);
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

            var btnSat = new RoundedButton { Text = "Satışı Tamamla", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnSat.Click += (s, e) => SatisYap();
            var btnTemizle = new RoundedButton { Text = "Temizle", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnTemizle.Click += (s, e) => Temizle();
            var btnKapat = new RoundedButton { Text = "Kapat", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnKapat.Click += (s, e) => Close();

            alt.Controls.Add(btnSat, 1, 0);
            alt.Controls.Add(btnTemizle, 2, 0);
            alt.Controls.Add(btnKapat, 3, 0);
            Controls.Add(alt);
        }

        // ---------------- Veri işleri ----------------
        private void UrunleriYukle()
        {
            cmbUrun.Items.Clear();
            DataTable t = Veritabani.Sorgula(
                "SELECT UrunId, Ad, Fiyat, Stok FROM Urunler WHERE Stok > 0 ORDER BY Ad");
            foreach (DataRow r in t.Rows)
            {
                cmbUrun.Items.Add(new Urun
                {
                    Id = Convert.ToInt32(r["UrunId"]),
                    Ad = r["Ad"].ToString(),
                    Fiyat = Convert.ToDecimal(r["Fiyat"]),
                    Stok = Convert.ToInt32(r["Stok"])
                });
            }
            cmbUrun.SelectedIndex = -1;
        }

        private void BugunkuSatislariYukle()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            DataTable t = Veritabani.Sorgula(
                @"SELECT substr(s.Tarih, 12, 5) AS Saat, u.Ad AS Urun, s.Adet AS Adet,
                         IFNULL(s.OdemeTuru, '-') AS Tur, s.Toplam AS Tutar
                  FROM Satislar s
                  INNER JOIN Urunler u ON u.UrunId = s.UrunId
                  WHERE substr(s.Tarih, 1, 10) = @b
                  ORDER BY s.SatisId DESC",
                new SQLiteParameter("@b", bugun));

            grid.Rows.Clear();
            decimal toplam = 0m;
            foreach (DataRow r in t.Rows)
            {
                decimal tutar = Convert.ToDecimal(r["Tutar"]);
                toplam += tutar;
                grid.Rows.Add(r["Saat"].ToString(), r["Urun"].ToString(), r["Adet"].ToString(),
                              r["Tur"].ToString(), tutar.ToString("N2", TR) + " ₺");
            }
            grid.ClearSelection();
            lblGunluk.Text = "Bugünkü satış: " + toplam.ToString("N2", TR) + " ₺";
        }

        private void KritikStokGuncelle()
        {
            DataTable t = Veritabani.Sorgula(
                "SELECT Ad, Stok FROM Urunler WHERE Stok <= @k ORDER BY Stok, Ad",
                new SQLiteParameter("@k", KritikStok));

            if (t.Rows.Count == 0)
            {
                lblKritik.ForeColor = Color.LightGreen;
                lblKritik.Text = "Kritik seviyede ürün yok.";
                return;
            }

            lblKritik.ForeColor = Color.IndianRed;
            string metin = "AZ KALAN ÜRÜNLER (" + KritikStok + " ve altı):";
            int sinir = Math.Min(t.Rows.Count, 5);
            for (int i = 0; i < sinir; i++)
            {
                metin += Environment.NewLine + t.Rows[i]["Ad"] + "  ->  " + t.Rows[i]["Stok"] + " adet";
            }
            if (t.Rows.Count > sinir)
            {
                metin += Environment.NewLine + "... ve " + (t.Rows.Count - sinir) + " ürün daha";
            }
            lblKritik.Text = metin;
        }

        // ---------------- İş mantığı ----------------
        private void Hesapla()
        {
            if (lblToplam == null || nudAdet == null || lblBilgi == null) return;

            Urun u = cmbUrun.SelectedItem as Urun;
            if (u == null)
            {
                lblToplam.Text = "Toplam: 0,00 ₺";
                lblBilgi.Text = "";
                return;
            }

            int adet = (int)nudAdet.Value;
            lblToplam.Text = "Toplam: " + (u.Fiyat * adet).ToString("N2", TR) + " ₺";
            lblBilgi.Text = adet > u.Stok ? "Stokta yalnızca " + u.Stok + " adet var." : "";
        }

        private void SatisYap()
        {
            Urun u = cmbUrun.SelectedItem as Urun;
            if (u == null)
            {
                lblBilgi.Text = "Önce bir ürün seçin.";
                return;
            }

            int adet = (int)nudAdet.Value;
            decimal toplam = u.Fiyat * adet;
            string tur = cmbTur.SelectedItem.ToString();

            try
            {
                // Stok yeterliyse düşer; yetmiyorsa hiçbir satır etkilenmez.
                int etkilenen = Veritabani.Calistir(
                    "UPDATE Urunler SET Stok = Stok - @a WHERE UrunId = @id AND Stok >= @a",
                    new SQLiteParameter("@a", adet),
                    new SQLiteParameter("@id", u.Id));

                if (etkilenen != 1)
                {
                    lblBilgi.Text = "Stok yetersiz, satış yapılamadı.";
                    UrunleriYukle();
                    KritikStokGuncelle();
                    return;
                }

                string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                Veritabani.Calistir(
                    "INSERT INTO Satislar (UrunId, Adet, BirimFiyat, Toplam, OdemeTuru, Tarih) " +
                    "VALUES (@u, @a, @b, @t, @tur, @z)",
                    new SQLiteParameter("@u", u.Id),
                    new SQLiteParameter("@a", adet),
                    new SQLiteParameter("@b", (double)u.Fiyat),
                    new SQLiteParameter("@t", (double)toplam),
                    new SQLiteParameter("@tur", tur),
                    new SQLiteParameter("@z", simdi));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                adet + " adet " + u.Ad + " satıldı: " + toplam.ToString("N2", TR) + " ₺",
                "Satış Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            UrunleriYukle();
            BugunkuSatislariYukle();
            KritikStokGuncelle();
            Hesapla();
        }

        private void Temizle()
        {
            cmbUrun.SelectedIndex = -1;
            nudAdet.Value = 1;
            cmbTur.SelectedIndex = 0;
            lblBilgi.Text = "";
            Hesapla();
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

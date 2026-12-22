using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace otomasyon
{
    // Mini Shop: salon içi ürün satışı. Birden fazla ürün sepete eklenir, tek fişle satılır; stok otomatik düşer.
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

        private class SepetKalemi
        {
            public int Id;
            public string Ad;
            public decimal Fiyat;
            public int Adet;
            public decimal Tutar { get { return Fiyat * Adet; } }
        }

        private ComboBox cmbUrun, cmbTur;
        private NumericUpDown nudAdet;
        private Label lblToplam, lblBilgi, lblKritik, lblGunluk;
        private DataGridView gridSepet, gridSatis;
        private readonly List<SepetKalemi> _sepet = new List<SepetKalemi>();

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
            SepetiGoster();
            BugunkuSatislariYukle();
            KritikStokGuncelle();
        }

        // ---------------- Sol panel: ürün seçimi ----------------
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
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Ürün", 32, 54));
            cmbUrun = MakeCombo(30, 76, 380);
            p.Controls.Add(cmbUrun);

            p.Controls.Add(MakeLabel("Adet", 32, 118));
            nudAdet = new NumericUpDown
            {
                Bounds = new Rectangle(30, 140, 110, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(nudAdet);

            var btnEkle = new RoundedButton { Text = "Sepete Ekle", Bounds = new Rectangle(170, 137, 240, 38) };
            btnEkle.BackColor = p.BackColor;
            btnEkle.Click += (s, e) => SepeteEkle();
            p.Controls.Add(btnEkle);

            p.Controls.Add(MakeLabel("Ödeme Türü", 32, 188));
            cmbTur = MakeCombo(30, 210, 380);
            cmbTur.Items.AddRange(new object[] { "Nakit", "Kredi Kartı" });
            cmbTur.SelectedIndex = 0;
            p.Controls.Add(cmbTur);

            lblToplam = new Label
            {
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 268, 400, 56)
            };
            p.Controls.Add(lblToplam);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 328, 400, 40)
            };
            p.Controls.Add(lblBilgi);

            lblKritik = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 378, 400, 130)
            };
            p.Controls.Add(lblKritik);
        }

        // ---------------- Sağ panel: sepet ve bugünkü satışlar ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "SEPET",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 8, p.Width, 32)
            });

            gridSepet = MakeGrid(new Rectangle(15, 42, p.Width - 30, 190));
            gridSepet.Columns.Add("id", "Id");
            gridSepet.Columns.Add("urun", "Ürün");
            gridSepet.Columns.Add("adet", "Adet");
            gridSepet.Columns.Add("birim", "Birim");
            gridSepet.Columns.Add("tutar", "Tutar");
            gridSepet.Columns["id"].Visible = false;
            gridSepet.Columns["urun"].FillWeight = 150;
            gridSepet.Columns["adet"].FillWeight = 50;
            p.Controls.Add(gridSepet);

            p.Controls.Add(new Label
            {
                Text = "BUGÜNKÜ SATIŞLAR",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 238, p.Width, 28)
            });

            gridSatis = MakeGrid(new Rectangle(15, 268, p.Width - 30, 200));
            gridSatis.Columns.Add("fis", "Fiş");
            gridSatis.Columns.Add("saat", "Saat");
            gridSatis.Columns.Add("urun", "Ürün");
            gridSatis.Columns.Add("adet", "Adet");
            gridSatis.Columns.Add("tutar", "Tutar");
            gridSatis.Columns["fis"].FillWeight = 40;
            gridSatis.Columns["saat"].FillWeight = 50;
            gridSatis.Columns["urun"].FillWeight = 130;
            gridSatis.Columns["adet"].FillWeight = 40;
            p.Controls.Add(gridSatis);

            lblGunluk = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 474, p.Width - 30, 32)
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
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(10)
            };
            for (int i = 0; i < 5; i++) alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            alt.Controls.Add(new Label(), 0, 0); // boşluk
            alt.Controls.Add(MakeBtn("Satışı Tamamla", (s, e) => SatisYap()), 1, 0);
            alt.Controls.Add(MakeBtn("Seçiliyi Çıkar", (s, e) => SeciliyiCikar()), 2, 0);
            alt.Controls.Add(MakeBtn("Sepeti Boşalt", (s, e) => SepetiBosalt()), 3, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 4, 0);
            Controls.Add(alt);
        }

        // ---------------- Veri ----------------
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
                @"SELECT IFNULL(CAST(s.FisNo AS TEXT), '-') AS Fis, substr(s.Tarih, 12, 5) AS Saat,
                         u.Ad AS Urun, s.Adet AS Adet, s.Toplam AS Tutar
                  FROM Satislar s
                  INNER JOIN Urunler u ON u.UrunId = s.UrunId
                  WHERE substr(s.Tarih, 1, 10) = @b
                  ORDER BY s.SatisId DESC",
                new SQLiteParameter("@b", bugun));

            gridSatis.Rows.Clear();
            decimal toplam = 0m;
            foreach (DataRow r in t.Rows)
            {
                decimal tutar = Convert.ToDecimal(r["Tutar"]);
                toplam += tutar;
                gridSatis.Rows.Add(r["Fis"].ToString(), r["Saat"].ToString(), r["Urun"].ToString(),
                                   r["Adet"].ToString(), tutar.ToString("N2", TR) + " ₺");
            }
            gridSatis.ClearSelection();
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

        // ---------------- Sepet ----------------
        private void SepeteEkle()
        {
            lblBilgi.Text = "";
            Urun u = cmbUrun.SelectedItem as Urun;
            if (u == null)
            {
                lblBilgi.Text = "Önce bir ürün seçin.";
                return;
            }

            int adet = (int)nudAdet.Value;
            SepetKalemi mevcut = _sepet.Find(k => k.Id == u.Id);
            int sepetteki = mevcut == null ? 0 : mevcut.Adet;

            if (sepetteki + adet > u.Stok)
            {
                lblBilgi.Text = "Stokta yalnızca " + u.Stok + " adet var (sepette " + sepetteki + ").";
                return;
            }

            if (mevcut == null)
            {
                _sepet.Add(new SepetKalemi { Id = u.Id, Ad = u.Ad, Fiyat = u.Fiyat, Adet = adet });
            }
            else
            {
                mevcut.Adet += adet;
            }

            cmbUrun.SelectedIndex = -1;
            nudAdet.Value = 1;
            SepetiGoster();
        }

        private void SepetiGoster()
        {
            gridSepet.Rows.Clear();
            decimal toplam = 0m;
            foreach (SepetKalemi k in _sepet)
            {
                gridSepet.Rows.Add(k.Id.ToString(), k.Ad, k.Adet.ToString(),
                                   k.Fiyat.ToString("N2", TR) + " ₺", k.Tutar.ToString("N2", TR) + " ₺");
                toplam += k.Tutar;
            }
            gridSepet.ClearSelection();
            lblToplam.Text = "Toplam: " + toplam.ToString("N2", TR) + " ₺";
        }

        private void SeciliyiCikar()
        {
            lblBilgi.Text = "";
            if (gridSepet.SelectedRows.Count == 0)
            {
                lblBilgi.Text = "Önce sepetten bir ürün seçin.";
                return;
            }

            int id = Convert.ToInt32(gridSepet.SelectedRows[0].Cells["id"].Value);
            _sepet.RemoveAll(k => k.Id == id);
            SepetiGoster();
        }

        private void SepetiBosalt()
        {
            lblBilgi.Text = "";
            _sepet.Clear();
            cmbUrun.SelectedIndex = -1;
            nudAdet.Value = 1;
            SepetiGoster();
        }

        // ---------------- Satış (tek fiş, tek işlemde) ----------------
        private void SatisYap()
        {
            lblBilgi.Text = "";
            if (_sepet.Count == 0)
            {
                lblBilgi.Text = "Sepet boş. Önce ürün ekleyin.";
                return;
            }

            string tur = cmbTur.SelectedItem.ToString();
            string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            decimal genelToplam = 0m;
            int fisNo;

            try
            {
                using (SQLiteConnection baglanti = Veritabani.BaglantiAc())
                using (SQLiteTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        using (var no = new SQLiteCommand(
                            "SELECT IFNULL(MAX(FisNo), 0) + 1 FROM Satislar", baglanti, islem))
                        {
                            fisNo = Convert.ToInt32(no.ExecuteScalar());
                        }

                        foreach (SepetKalemi k in _sepet)
                        {
                            // Stok yeterliyse düşer; yetmiyorsa tüm satış geri alınır.
                            using (var guncelle = new SQLiteCommand(
                                "UPDATE Urunler SET Stok = Stok - @a WHERE UrunId = @id AND Stok >= @a",
                                baglanti, islem))
                            {
                                guncelle.Parameters.Add(new SQLiteParameter("@a", k.Adet));
                                guncelle.Parameters.Add(new SQLiteParameter("@id", k.Id));
                                if (guncelle.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(k.Ad + " için stok yetersiz.");
                                }
                            }

                            using (var ekle = new SQLiteCommand(
                                "INSERT INTO Satislar (UrunId, Adet, BirimFiyat, Toplam, OdemeTuru, Tarih, FisNo) " +
                                "VALUES (@u, @a, @b, @t, @tur, @z, @f)", baglanti, islem))
                            {
                                ekle.Parameters.Add(new SQLiteParameter("@u", k.Id));
                                ekle.Parameters.Add(new SQLiteParameter("@a", k.Adet));
                                ekle.Parameters.Add(new SQLiteParameter("@b", (double)k.Fiyat));
                                ekle.Parameters.Add(new SQLiteParameter("@t", (double)k.Tutar));
                                ekle.Parameters.Add(new SQLiteParameter("@tur", tur));
                                ekle.Parameters.Add(new SQLiteParameter("@z", simdi));
                                ekle.Parameters.Add(new SQLiteParameter("@f", fisNo));
                                ekle.ExecuteNonQuery();
                            }
                            genelToplam += k.Tutar;
                        }

                        islem.Commit();
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış tamamlanamadı: " + ex.Message, "TORA GYM",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UrunleriYukle();
                KritikStokGuncelle();
                return;
            }

            var fis = new StringBuilder();
            fis.AppendLine("Fiş No: " + fisNo);
            foreach (SepetKalemi k in _sepet)
            {
                fis.AppendLine(k.Adet + " x " + k.Ad + "   " + k.Tutar.ToString("N2", TR) + " ₺");
            }
            fis.AppendLine();
            fis.AppendLine("Toplam: " + genelToplam.ToString("N2", TR) + " ₺  (" + tur + ")");

            MessageBox.Show(fis.ToString(), "Satış Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _sepet.Clear();
            cmbTur.SelectedIndex = 0;
            UrunleriYukle();
            SepetiGoster();
            BugunkuSatislariYukle();
            KritikStokGuncelle();
        }

        // ---------------- Yardımcılar ----------------
        private DataGridView MakeGrid(Rectangle sinir)
        {
            var g = new DataGridView
            {
                Bounds = sinir,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                BackgroundColor = GymTheme.Dark,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(60, 60, 60),
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = GymTheme.Black;
            g.ColumnHeadersDefaultCellStyle.ForeColor = GymTheme.Orange;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = GymTheme.Black;
            g.DefaultCellStyle.BackColor = GymTheme.Dark;
            g.DefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            return g;
        }

        private RoundedButton MakeBtn(string text, EventHandler onClick)
        {
            var b = new RoundedButton { Text = text, Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            b.Click += onClick;
            return b;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private ComboBox MakeCombo(int x, int y, int width)
        {
            return new ComboBox
            {
                Bounds = new Rectangle(x, y, width, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }
    }
}

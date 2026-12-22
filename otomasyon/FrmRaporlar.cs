using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace otomasyon
{
    // Raporlar: listeden bir rapor seçilir, tablo ve özet görünür, istenirse CSV (Excel) dosyasına aktarılır.
    public class FrmRaporlar : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private static readonly string[] RaporAdlari =
        {
            "Gelir Özeti",
            "Süresi Bitecek Üyeler",
            "Devam Raporu (en çok gelenler)",
            "Devamsız Üyeler",
            "Paket Dağılımı",
            "Antrenör Özeti",
            "Ürün Satışları"
        };

        private ComboBox cmbRapor;
        private DateTimePicker dtpBas, dtpBit;
        private NumericUpDown nudGun;
        private Label lblBas, lblBit, lblGun, lblOzet;
        private DataGridView grid;
        private DataTable _sonTablo;

        public FrmRaporlar()
        {
            Text = "TORA GYM - Raporlar";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildTopPanel();
            BuildResultPanel();
            BuildBottomBar();

            cmbRapor.SelectedIndex = 0; // ilk rapor otomatik açılır
        }

        // ---------------- Üst panel: rapor seçimi ----------------
        private void BuildTopPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 945, 96), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(MakeLabel("Rapor", 24, 14));
            cmbRapor = new ComboBox
            {
                Bounds = new Rectangle(22, 38, 330, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRapor.Items.AddRange(RaporAdlari);
            cmbRapor.SelectedIndexChanged += (s, e) => RaporSecildi();
            p.Controls.Add(cmbRapor);

            lblBas = MakeLabel("Başlangıç", 384, 14);
            p.Controls.Add(lblBas);
            dtpBas = new DateTimePicker
            {
                Bounds = new Rectangle(382, 38, 160, 32),
                Font = new Font("Segoe UI", 12F),
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            };
            p.Controls.Add(dtpBas);

            lblBit = MakeLabel("Bitiş", 564, 14);
            p.Controls.Add(lblBit);
            dtpBit = new DateTimePicker
            {
                Bounds = new Rectangle(562, 38, 160, 32),
                Font = new Font("Segoe UI", 12F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            p.Controls.Add(dtpBit);

            lblGun = MakeLabel("Gün sayısı", 384, 14);
            p.Controls.Add(lblGun);
            nudGun = new NumericUpDown
            {
                Bounds = new Rectangle(382, 38, 110, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 365,
                Value = 7,
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(nudGun);

            p.Controls.Add(new Label
            {
                Text = "Tarih ya da gün sayısını değiştirip 'Raporu Getir'e basın.",
                ForeColor = Color.LightGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(24, 74)
            });
        }

        // ---------------- Sonuç paneli ----------------
        private void BuildResultPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 126, 945, 414), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 15, p.Width - 30, 336),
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
                Font = new Font("Segoe UI", 10.5F)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = GymTheme.Black;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = GymTheme.Orange;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GymTheme.Black;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 34;
            grid.DefaultCellStyle.BackColor = GymTheme.Dark;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle.FormatProvider = TR;
            p.Controls.Add(grid);

            lblOzet = new Label
            {
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(15, 360, p.Width - 30, 40)
            };
            p.Controls.Add(lblOzet);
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
            alt.Controls.Add(MakeBtn("Raporu Getir", (s, e) => RaporuGetir()), 1, 0);
            alt.Controls.Add(MakeBtn("CSV'ye Aktar", (s, e) => CsvAktar()), 2, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 3, 0);
            Controls.Add(alt);
        }

        // ---------------- Rapor seçimi ----------------
        private void RaporSecildi()
        {
            int i = cmbRapor.SelectedIndex;

            bool tarihAraligi = (i == 0 || i == 2 || i == 6);
            bool gunSayisi = (i == 1 || i == 3);

            lblBas.Visible = tarihAraligi;
            dtpBas.Visible = tarihAraligi;
            lblBit.Visible = tarihAraligi;
            dtpBit.Visible = tarihAraligi;
            lblGun.Visible = gunSayisi;
            nudGun.Visible = gunSayisi;

            if (i == 1)
            {
                lblGun.Text = "Kaç gün içinde bitecek?";
                nudGun.Value = 7;
            }
            else if (i == 3)
            {
                lblGun.Text = "Kaç gündür gelmedi?";
                nudGun.Value = 14;
            }

            RaporuGetir();
        }

        private static string Tarih(DateTime t)
        {
            return t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static decimal Topla(DataTable t, string kolon)
        {
            decimal toplam = 0m;
            foreach (DataRow r in t.Rows)
            {
                if (r[kolon] != DBNull.Value) toplam += Convert.ToDecimal(r[kolon]);
            }
            return toplam;
        }

        private static string Para(decimal d)
        {
            return d.ToString("N2", TR) + " ₺";
        }

        private void RaporuGetir()
        {
            int i = cmbRapor.SelectedIndex;
            if (i < 0) return;

            if (dtpBas.Visible && dtpBas.Value.Date > dtpBit.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz.", "Tarih hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bugun = Tarih(DateTime.Today);
            string bas = Tarih(dtpBas.Value.Date);
            string bit = Tarih(dtpBit.Value.Date);
            int gun = (int)nudGun.Value;

            DataTable t;
            string ozet;
            string[] paraKolonlari = new string[0];

            try
            {
                switch (i)
                {
                    case 0: // Gelir Özeti
                        t = Veritabani.Sorgula(
                            @"SELECT strftime('%d.%m.%Y', Gun) AS ""Tarih"",
                                     SUM(Uyelik) AS ""Üyelik Geliri"",
                                     SUM(Satis) AS ""Ürün Satışı"",
                                     SUM(Uyelik) + SUM(Satis) AS ""Toplam""
                              FROM (
                                  SELECT substr(Tarih, 1, 10) AS Gun, Tutar AS Uyelik, 0 AS Satis
                                  FROM Odemeler WHERE substr(Tarih, 1, 10) BETWEEN @bas AND @bit
                                  UNION ALL
                                  SELECT substr(Tarih, 1, 10) AS Gun, 0 AS Uyelik, Toplam AS Satis
                                  FROM Satislar WHERE substr(Tarih, 1, 10) BETWEEN @bas AND @bit
                              )
                              GROUP BY Gun
                              ORDER BY Gun DESC",
                            new SQLiteParameter("@bas", bas),
                            new SQLiteParameter("@bit", bit));
                        paraKolonlari = new[] { "Üyelik Geliri", "Ürün Satışı", "Toplam" };
                        ozet = "Toplam gelir: " + Para(Topla(t, "Toplam")) +
                               "   (Üyelik: " + Para(Topla(t, "Üyelik Geliri")) +
                               "  +  Ürün: " + Para(Topla(t, "Ürün Satışı")) + ")";
                        break;

                    case 1: // Süresi Bitecek Üyeler
                        t = Veritabani.Sorgula(
                            @"SELECT u.UyeId AS ""Üye No"", u.AdSoyad AS ""Ad Soyad"",
                                     IFNULL(u.Telefon, '') AS ""Telefon"",
                                     strftime('%d.%m.%Y', k.Son) AS ""Bitiş"",
                                     CAST(julianday(k.Son) - julianday(@bugun) AS INTEGER) AS ""Kalan Gün""
                              FROM Uyeler u
                              INNER JOIN (SELECT UyeId, MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) k
                                  ON k.UyeId = u.UyeId
                              WHERE k.Son >= @bugun AND k.Son <= @bitis
                              ORDER BY k.Son, u.AdSoyad",
                            new SQLiteParameter("@bugun", bugun),
                            new SQLiteParameter("@bitis", Tarih(DateTime.Today.AddDays(gun))));
                        ozet = t.Rows.Count + " üyenin üyeliği " + gun + " gün içinde bitiyor.";
                        break;

                    case 2: // Devam Raporu: aynı gün birden çok giriş tek gün sayılır, çıkış yapılanların süresi toplanır
                        t = Veritabani.Sorgula(
                            @"SELECT ""Üye No"", ""Ad Soyad"", ""Devam (Gün)"", ""Giriş Sayısı"",
                                     (""Dk"" / 60) || ' sa ' || (""Dk"" % 60) || ' dk' AS ""Toplam Süre"",
                                     ""Son Giriş""
                              FROM (
                                  SELECT u.UyeId AS ""Üye No"", u.AdSoyad AS ""Ad Soyad"",
                                         COUNT(DISTINCT substr(y.GirisZamani, 1, 10)) AS ""Devam (Gün)"",
                                         COUNT(*) AS ""Giriş Sayısı"",
                                         CAST(ROUND(SUM(CASE WHEN y.CikisZamani IS NOT NULL
                                              THEN (julianday(y.CikisZamani) - julianday(y.GirisZamani)) * 1440
                                              ELSE 0 END)) AS INTEGER) AS ""Dk"",
                                         strftime('%d.%m.%Y %H:%M', MAX(y.GirisZamani)) AS ""Son Giriş""
                                  FROM Yoklamalar y
                                  INNER JOIN Uyeler u ON u.UyeId = y.UyeId
                                  WHERE substr(y.GirisZamani, 1, 10) BETWEEN @bas AND @bit
                                  GROUP BY u.UyeId, u.AdSoyad
                              )
                              ORDER BY ""Devam (Gün)"" DESC, ""Giriş Sayısı"" DESC, ""Ad Soyad""",
                            new SQLiteParameter("@bas", bas),
                            new SQLiteParameter("@bit", bit));
                        ozet = "Toplam " + Topla(t, "Giriş Sayısı").ToString("N0", TR) + " giriş, " +
                               t.Rows.Count + " farklı üye.";
                        break;

                    case 3: // Devamsız Üyeler (aktif üyeliği olup uzun süredir gelmeyenler)
                        t = Veritabani.Sorgula(
                            @"SELECT u.UyeId AS ""Üye No"", u.AdSoyad AS ""Ad Soyad"",
                                     IFNULL(u.Telefon, '') AS ""Telefon"",
                                     IFNULL(strftime('%d.%m.%Y', s.Son), 'Hiç gelmedi') AS ""Son Giriş"",
                                     strftime('%d.%m.%Y', k.Son) AS ""Üyelik Bitişi""
                              FROM Uyeler u
                              INNER JOIN (SELECT UyeId, MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) k
                                  ON k.UyeId = u.UyeId
                              LEFT JOIN (SELECT UyeId, MAX(substr(GirisZamani, 1, 10)) AS Son
                                         FROM Yoklamalar GROUP BY UyeId) s
                                  ON s.UyeId = u.UyeId
                              WHERE k.Son >= @bugun AND (s.Son IS NULL OR s.Son < @esik)
                              ORDER BY s.Son, u.AdSoyad",
                            new SQLiteParameter("@bugun", bugun),
                            new SQLiteParameter("@esik", Tarih(DateTime.Today.AddDays(-gun))));
                        ozet = t.Rows.Count + " aktif üye son " + gun + " gündür salona gelmedi.";
                        break;

                    case 4: // Paket Dağılımı
                        t = Veritabani.Sorgula(
                            @"SELECT p.Ad AS ""Paket"", p.SureAy AS ""Süre (Ay)"",
                                     (SELECT COUNT(*) FROM Uyelikler k WHERE k.PaketId = p.PaketId) AS ""Satılan"",
                                     (SELECT COUNT(*) FROM Uyelikler k
                                      WHERE k.PaketId = p.PaketId AND k.Baslangic <= @bugun AND k.Bitis >= @bugun) AS ""Aktif"",
                                     (SELECT IFNULL(SUM(o.Tutar), 0) FROM Odemeler o WHERE o.PaketAd = p.Ad) AS ""Gelir""
                              FROM Paketler p
                              ORDER BY p.SureAy",
                            new SQLiteParameter("@bugun", bugun));
                        paraKolonlari = new[] { "Gelir" };
                        ozet = "Toplam satılan paket: " + Topla(t, "Satılan").ToString("N0", TR) +
                               "   Aktif üyelik: " + Topla(t, "Aktif").ToString("N0", TR) +
                               "   Gelir: " + Para(Topla(t, "Gelir"));
                        break;

                    case 5: // Antrenör Özeti
                        t = Veritabani.Sorgula(
                            @"SELECT a.AdSoyad AS ""Antrenör"", IFNULL(a.Uzmanlik, '') AS ""Uzmanlık"",
                                     (SELECT COUNT(*) FROM UyeAntrenorler ua WHERE ua.AntrenorId = a.AntrenorId) AS ""Üye Sayısı"",
                                     (SELECT COUNT(*) FROM Dersler d WHERE d.AntrenorId = a.AntrenorId) AS ""Haftalık Ders"",
                                     (SELECT COUNT(*) FROM AntrenmanProgramlari ap WHERE ap.AntrenorId = a.AntrenorId) AS ""Program Hareketi""
                              FROM Antrenorler a
                              ORDER BY a.AdSoyad");
                        ozet = t.Rows.Count + " antrenör, toplam " +
                               Topla(t, "Üye Sayısı").ToString("N0", TR) + " üye ataması, " +
                               Topla(t, "Haftalık Ders").ToString("N0", TR) + " haftalık ders.";
                        break;

                    default: // Ürün Satışları
                        t = Veritabani.Sorgula(
                            @"SELECT u.Ad AS ""Ürün"", u.Kategori AS ""Kategori"",
                                     SUM(s.Adet) AS ""Adet"", SUM(s.Toplam) AS ""Tutar"", u.Stok AS ""Kalan Stok""
                              FROM Satislar s
                              INNER JOIN Urunler u ON u.UrunId = s.UrunId
                              WHERE substr(s.Tarih, 1, 10) BETWEEN @bas AND @bit
                              GROUP BY u.UrunId, u.Ad, u.Kategori, u.Stok
                              ORDER BY SUM(s.Toplam) DESC",
                            new SQLiteParameter("@bas", bas),
                            new SQLiteParameter("@bit", bit));
                        paraKolonlari = new[] { "Tutar" };
                        ozet = "Toplam satış: " + Para(Topla(t, "Tutar")) + "   " +
                               Topla(t, "Adet").ToString("N0", TR) + " adet";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor hazırlanamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _sonTablo = t;
            grid.DataSource = t;
            foreach (string kolon in paraKolonlari)
            {
                if (grid.Columns[kolon] != null) grid.Columns[kolon].DefaultCellStyle.Format = "N2";
            }
            grid.ClearSelection();

            lblOzet.Text = t.Rows.Count == 0 ? "Bu rapor için kayıt bulunamadı." : ozet;
        }

        // ---------------- CSV (Excel) aktarma ----------------
        private static string CsvHucre(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "";

            string metin;
            if (deger is double || deger is decimal || deger is float)
            {
                metin = Convert.ToDecimal(deger).ToString("0.00", TR);
            }
            else
            {
                metin = Convert.ToString(deger, TR);
            }

            if (metin.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0)
            {
                metin = "\"" + metin.Replace("\"", "\"\"") + "\"";
            }
            return metin;
        }

        private void CsvAktar()
        {
            if (_sonTablo == null || _sonTablo.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak kayıt yok. Önce bir rapor getirin.", "TORA GYM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var kaydet = new SaveFileDialog())
            {
                kaydet.Filter = "CSV dosyası (Excel'de açılır)|*.csv";
                kaydet.FileName = "Rapor_" + DateTime.Today.ToString("yyyy-MM-dd");
                if (kaydet.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();

                    var baslik = new string[_sonTablo.Columns.Count];
                    for (int c = 0; c < baslik.Length; c++) baslik[c] = CsvHucre(_sonTablo.Columns[c].ColumnName);
                    sb.AppendLine(string.Join(";", baslik));

                    foreach (DataRow r in _sonTablo.Rows)
                    {
                        var hucreler = new string[_sonTablo.Columns.Count];
                        for (int c = 0; c < hucreler.Length; c++) hucreler[c] = CsvHucre(r[c]);
                        sb.AppendLine(string.Join(";", hucreler));
                    }

                    File.WriteAllText(kaydet.FileName, sb.ToString(), new UTF8Encoding(true));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Rapor kaydedildi. Dosyayı Excel ile açabilirsiniz.", "TORA GYM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ---------------- Yardımcılar ----------------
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
    }
}

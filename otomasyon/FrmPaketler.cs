using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Paket yönetimi: üyelik paketlerinin adını, süresini ve fiyatını yönetir.
    public class FrmPaketler : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private TextBox txtAd, txtFiyat;
        private NumericUpDown nudSure;
        private CheckBox chkSatista;
        private DataGridView grid;
        private Label lblBilgi, lblAylik;
        private int _paketId = -1;
        private string _eskiAd = "";

        public FrmPaketler()
        {
            Text = "TORA GYM - Paket Yönetimi";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            Listele();
            AylikHesapla();
        }

        // ---------------- Sol panel: paket formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "PAKET BİLGİSİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Paket adı (örnek: 3 Aylık, Öğrenci)", 32, 54));
            txtAd = MakeTextBox(30, 76, 380);
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Süre (ay)", 32, 118));
            nudSure = new NumericUpDown
            {
                Bounds = new Rectangle(30, 140, 110, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 36,
                Value = 1,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudSure.ValueChanged += (s, e) => AylikHesapla();
            p.Controls.Add(nudSure);

            p.Controls.Add(MakeLabel("Fiyat (₺)", 187, 118));
            txtFiyat = MakeTextBox(185, 140, 225);
            txtFiyat.TextChanged += (s, e) => AylikHesapla();
            p.Controls.Add(txtFiyat);

            lblAylik = new Label
            {
                ForeColor = Color.LightGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(32, 178, 380, 24)
            };
            p.Controls.Add(lblAylik);

            chkSatista = new CheckBox
            {
                Text = "Satışta (Ödeme ekranında görünsün)",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10.5F),
                AutoSize = true,
                Checked = true,
                Cursor = Cursors.Hand,
                Location = new Point(32, 212)
            };
            p.Controls.Add(chkSatista);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 252, 400, 60)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Fiyat ya da süreyi değiştirmek yalnızca yeni ödemeleri etkiler," + Environment.NewLine +
                       "geçmiş ödemeler ve mevcut üyelikler olduğu gibi kalır." + Environment.NewLine +
                       "Satılmış bir paketi silmek yerine 'Satışta' kutusunu kapatın.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 340, 400, 80)
            });
        }

        // ---------------- Sağ panel: paket tablosu ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "PAKETLER",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 52, p.Width - 30, 450),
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
            grid.DefaultCellStyle.BackColor = GymTheme.Dark;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.Columns.Add("id", "Id");
            grid.Columns.Add("ad", "Paket");
            grid.Columns.Add("sure", "Süre (ay)");
            grid.Columns.Add("fiyat", "Fiyat");
            grid.Columns.Add("durum", "Durum");
            grid.Columns.Add("satilan", "Satılan");
            grid.Columns.Add("fiyatham", "FiyatHam");
            grid.Columns.Add("aktif", "Aktif");
            grid.Columns["id"].Visible = false;
            grid.Columns["fiyatham"].Visible = false;
            grid.Columns["aktif"].Visible = false;
            grid.CellClick += Grid_CellClick;
            p.Controls.Add(grid);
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

            alt.Controls.Add(MakeBtn("Ekle", (s, e) => Ekle()), 0, 0);
            alt.Controls.Add(MakeBtn("Güncelle", (s, e) => Guncelle()), 1, 0);
            alt.Controls.Add(MakeBtn("Sil", (s, e) => Sil()), 2, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 3, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 4, 0);
            Controls.Add(alt);
        }

        // ---------------- Listeleme ----------------
        private void Listele()
        {
            DataTable t = Veritabani.Sorgula(
                @"SELECT p.PaketId, p.Ad, p.SureAy, p.Fiyat, IFNULL(p.Aktif, 1) AS Aktif,
                         (SELECT COUNT(*) FROM Uyelikler k WHERE k.PaketId = p.PaketId) AS Satilan
                  FROM Paketler p
                  ORDER BY p.SureAy, p.Ad");

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                decimal fiyat = Convert.ToDecimal(r["Fiyat"]);
                bool aktif = Convert.ToInt32(r["Aktif"]) == 1;

                int satir = grid.Rows.Add(
                    r["PaketId"].ToString(),
                    r["Ad"].ToString(),
                    r["SureAy"].ToString(),
                    fiyat.ToString("N2", TR) + " ₺",
                    aktif ? "Satışta" : "Kapalı",
                    r["Satilan"].ToString(),
                    fiyat.ToString(CultureInfo.InvariantCulture),
                    aktif ? "1" : "0");

                grid.Rows[satir].Cells["durum"].Style.ForeColor = aktif ? Color.LightGreen : Color.LightGray;
            }
            grid.ClearSelection();

            if (_paketId != -1)
            {
                foreach (DataGridViewRow satir in grid.Rows)
                {
                    if (Convert.ToInt32(satir.Cells["id"].Value) == _paketId)
                    {
                        satir.Selected = true;
                        break;
                    }
                }
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = grid.Rows[e.RowIndex];

            _paketId = Convert.ToInt32(satir.Cells["id"].Value);
            _eskiAd = satir.Cells["ad"].Value.ToString();
            txtAd.Text = _eskiAd;
            nudSure.Value = Convert.ToDecimal(satir.Cells["sure"].Value);
            decimal fiyat = decimal.Parse(satir.Cells["fiyatham"].Value.ToString(), CultureInfo.InvariantCulture);
            txtFiyat.Text = fiyat.ToString("0.##", TR);
            chkSatista.Checked = satir.Cells["aktif"].Value.ToString() == "1";
            lblBilgi.Text = "";
        }

        // ---------------- Hesap ve doğrulama ----------------
        private static bool FiyatOku(string metin, out decimal fiyat)
        {
            return decimal.TryParse(metin.Replace("₺", "").Trim().Replace('.', ','),
                NumberStyles.AllowDecimalPoint, TR, out fiyat);
        }

        private void AylikHesapla()
        {
            if (lblAylik == null || txtFiyat == null || nudSure == null) return;

            decimal fiyat;
            if (FiyatOku(txtFiyat.Text, out fiyat) && fiyat > 0)
            {
                lblAylik.Text = "Aylık eşdeğeri: " + (fiyat / nudSure.Value).ToString("N2", TR) + " ₺";
            }
            else
            {
                lblAylik.Text = "";
            }
        }

        private bool Dogrula(out string ad, out decimal fiyat)
        {
            ad = txtAd.Text.Trim();
            fiyat = 0m;
            lblBilgi.Text = "";

            if (ad == "")
            {
                lblBilgi.Text = "Paket adı boş olamaz.";
                return false;
            }
            if (ad.Length > 30)
            {
                lblBilgi.Text = "Paket adı en fazla 30 karakter olabilir.";
                return false;
            }
            if (!FiyatOku(txtFiyat.Text, out fiyat) || fiyat <= 0 || fiyat > 100000)
            {
                lblBilgi.Text = "Fiyat 0'dan büyük bir sayı olmalı (örnek: 1500 ya da 1500,50).";
                return false;
            }

            DataTable ayni = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Paketler WHERE Ad=@a COLLATE NOCASE AND PaketId<>@id",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@id", _paketId));
            if (Convert.ToInt32(ayni.Rows[0][0]) > 0)
            {
                lblBilgi.Text = "Bu adda bir paket zaten var.";
                return false;
            }
            return true;
        }

        // ---------------- İşlemler ----------------
        private void Ekle()
        {
            string ad;
            decimal fiyat;
            if (!Dogrula(out ad, out fiyat)) return;

            Veritabani.Calistir(
                "INSERT INTO Paketler (Ad, SureAy, Fiyat, Aktif) VALUES (@a, @s, @f, @k)",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@s", (int)nudSure.Value),
                new SQLiteParameter("@f", (double)fiyat),
                new SQLiteParameter("@k", chkSatista.Checked ? 1 : 0));

            MessageBox.Show("Paket eklendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (_paketId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir paket seçin.";
                return;
            }

            string ad;
            decimal fiyat;
            if (!Dogrula(out ad, out fiyat)) return;

            Veritabani.Calistir(
                "UPDATE Paketler SET Ad=@a, SureAy=@s, Fiyat=@f, Aktif=@k WHERE PaketId=@id",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@s", (int)nudSure.Value),
                new SQLiteParameter("@f", (double)fiyat),
                new SQLiteParameter("@k", chkSatista.Checked ? 1 : 0),
                new SQLiteParameter("@id", _paketId));

            // Paket adı değiştiyse geçmiş ödemelerdeki adı da güncelle (raporlar tutarlı kalsın)
            if (!string.Equals(_eskiAd, ad, StringComparison.Ordinal))
            {
                Veritabani.Calistir("UPDATE Odemeler SET PaketAd=@yeni WHERE PaketAd=@eski",
                    new SQLiteParameter("@yeni", ad),
                    new SQLiteParameter("@eski", _eskiAd));
                _eskiAd = ad;
            }

            MessageBox.Show("Paket güncellendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void Sil()
        {
            if (_paketId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir paket seçin.";
                return;
            }

            DataTable kullanim = Veritabani.Sorgula(
                "SELECT (SELECT COUNT(*) FROM Uyelikler WHERE PaketId=@id) + " +
                "(SELECT COUNT(*) FROM Odemeler WHERE PaketAd=@ad)",
                new SQLiteParameter("@id", _paketId),
                new SQLiteParameter("@ad", _eskiAd));
            int sayi = Convert.ToInt32(kullanim.Rows[0][0]);
            if (sayi > 0)
            {
                MessageBox.Show(
                    "Bu paket daha önce satılmış, silinemez." + Environment.NewLine +
                    "Satıştan kaldırmak için 'Satışta' kutusunu kapatıp Güncelle'ye basın.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(_eskiAd + " paketi silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM Paketler WHERE PaketId=@id", new SQLiteParameter("@id", _paketId));
            Temizle();
            Listele();
        }

        private void Temizle()
        {
            _paketId = -1;
            _eskiAd = "";
            txtAd.Clear();
            txtFiyat.Clear();
            nudSure.Value = 1;
            chkSatista.Checked = true;
            lblBilgi.Text = "";
            grid.ClearSelection();
            txtAd.Focus();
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

        private TextBox MakeTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Bounds = new Rectangle(x, y, width, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}

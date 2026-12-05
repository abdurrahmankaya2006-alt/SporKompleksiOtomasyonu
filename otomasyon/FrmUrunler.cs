using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Ürün ve stok yönetimi (yönetici): su, protein tozu, kreatin gibi ürünleri ekler, günceller, siler.
    public class FrmUrunler : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");
        private const int KritikStok = 5;

        private TextBox txtAd, txtFiyat, txtStok;
        private ComboBox cmbKategori;
        private DataGridView grid;
        private Label lblBilgi;
        private int _urunId = -1;

        public FrmUrunler()
        {
            Text = "TORA GYM - Ürün ve Stok";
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
        }

        // ---------------- Sol panel: ürün formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜRÜN BİLGİSİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 12, p.Width, 38)
            });

            p.Controls.Add(MakeLabel("Ürün Adı", 62));
            txtAd = MakeTextBox(86, 380);
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Kategori", 130));
            cmbKategori = new ComboBox
            {
                Bounds = new Rectangle(30, 154, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbKategori.Items.AddRange(new object[] { "İçecek", "Takviye", "Yiyecek", "Aksesuar", "Diğer" });
            p.Controls.Add(cmbKategori);

            p.Controls.Add(MakeLabel("Fiyat (₺)", 198));
            txtFiyat = MakeTextBox(222, 180);
            p.Controls.Add(txtFiyat);

            p.Controls.Add(MakeLabel("Stok Adedi", 266));
            txtStok = MakeTextBox(290, 180);
            p.Controls.Add(txtStok);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 340, 400, 44)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Güncellemek ya da silmek için sağdaki tablodan bir ürüne tıklayın." + Environment.NewLine +
                       "Fiyatı virgülle yazın (örnek: 15,50).",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 400, 400, 60)
            });
        }

        // ---------------- Sağ panel: ürün tablosu ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜRÜNLER",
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
                MultiSelect = false,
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
            grid.Columns.Add("id", "Id");
            grid.Columns.Add("ad", "Ürün");
            grid.Columns.Add("kategori", "Kategori");
            grid.Columns.Add("fiyat", "Fiyat");
            grid.Columns.Add("stok", "Stok");
            grid.Columns.Add("fiyatham", "FiyatHam");
            grid.Columns["id"].Visible = false;
            grid.Columns["fiyatham"].Visible = false;
            grid.CellClick += Grid_CellClick;
            p.Controls.Add(grid);

            p.Controls.Add(new Label
            {
                Text = "Kırmızı stok: kritik seviye (" + KritikStok + " ve altı)",
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 468, p.Width - 30, 30)
            });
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

        // ---------------- İş mantığı ----------------
        private void Listele()
        {
            DataTable t = Veritabani.Sorgula(
                "SELECT UrunId, Ad, Kategori, Fiyat, Stok FROM Urunler ORDER BY Ad");

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                decimal fiyat = Convert.ToDecimal(r["Fiyat"]);
                int stok = Convert.ToInt32(r["Stok"]);
                int i = grid.Rows.Add(
                    r["UrunId"].ToString(),
                    r["Ad"].ToString(),
                    r["Kategori"].ToString(),
                    fiyat.ToString("N2", TR) + " ₺",
                    stok.ToString(),
                    fiyat.ToString(CultureInfo.InvariantCulture));

                if (stok <= KritikStok)
                {
                    grid.Rows[i].Cells["stok"].Style.ForeColor = Color.IndianRed;
                    grid.Rows[i].Cells["stok"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
            grid.ClearSelection();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = grid.Rows[e.RowIndex];

            _urunId = Convert.ToInt32(satir.Cells["id"].Value);
            txtAd.Text = satir.Cells["ad"].Value.ToString();
            cmbKategori.SelectedIndex = cmbKategori.FindStringExact(satir.Cells["kategori"].Value.ToString());
            decimal fiyat = decimal.Parse(satir.Cells["fiyatham"].Value.ToString(), CultureInfo.InvariantCulture);
            txtFiyat.Text = fiyat.ToString("0.##", TR);
            txtStok.Text = satir.Cells["stok"].Value.ToString();
            lblBilgi.Text = "";
        }

        // Formdaki bilgileri kontrol eder; hata varsa mesajı yazar ve false döner.
        private bool Dogrula(out decimal fiyat, out int stok)
        {
            fiyat = 0m;
            stok = 0;
            lblBilgi.Text = "";

            if (txtAd.Text.Trim() == "")
            {
                lblBilgi.Text = "Ürün adı boş olamaz.";
                return false;
            }
            if (cmbKategori.SelectedIndex == -1)
            {
                lblBilgi.Text = "Kategori seçin.";
                return false;
            }
            if (!decimal.TryParse(txtFiyat.Text.Replace("₺", "").Trim(),
                    NumberStyles.AllowDecimalPoint, TR, out fiyat) || fiyat <= 0)
            {
                lblBilgi.Text = "Fiyat sıfırdan büyük bir sayı olmalı (örnek: 15,50).";
                return false;
            }
            if (!int.TryParse(txtStok.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out stok))
            {
                lblBilgi.Text = "Stok adedi tam sayı olmalı (0 veya daha büyük).";
                return false;
            }
            return true;
        }

        private void Ekle()
        {
            decimal fiyat;
            int stok;
            if (!Dogrula(out fiyat, out stok)) return;

            try
            {
                Veritabani.Calistir(
                    "INSERT INTO Urunler (Ad, Kategori, Fiyat, Stok) VALUES (@a, @k, @f, @s)",
                    new SQLiteParameter("@a", txtAd.Text.Trim()),
                    new SQLiteParameter("@k", cmbKategori.Text),
                    new SQLiteParameter("@f", (double)fiyat),
                    new SQLiteParameter("@s", stok));
            }
            catch (SQLiteException)
            {
                lblBilgi.Text = "Bu adda bir ürün zaten var.";
                return;
            }

            MessageBox.Show("Ürün eklendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (_urunId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir ürün seçin.";
                return;
            }

            decimal fiyat;
            int stok;
            if (!Dogrula(out fiyat, out stok)) return;

            try
            {
                Veritabani.Calistir(
                    "UPDATE Urunler SET Ad=@a, Kategori=@k, Fiyat=@f, Stok=@s WHERE UrunId=@id",
                    new SQLiteParameter("@a", txtAd.Text.Trim()),
                    new SQLiteParameter("@k", cmbKategori.Text),
                    new SQLiteParameter("@f", (double)fiyat),
                    new SQLiteParameter("@s", stok),
                    new SQLiteParameter("@id", _urunId));
            }
            catch (SQLiteException)
            {
                lblBilgi.Text = "Bu adda başka bir ürün zaten var.";
                return;
            }

            MessageBox.Show("Ürün güncellendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }

        private void Sil()
        {
            if (_urunId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir ürün seçin.";
                return;
            }

            DataTable satisSayisi = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Satislar WHERE UrunId=@id",
                new SQLiteParameter("@id", _urunId));
            if (Convert.ToInt32(satisSayisi.Rows[0][0]) > 0)
            {
                MessageBox.Show(
                    "Bu ürünün satış kayıtları var, silinemez." + Environment.NewLine +
                    "İsterseniz stok adedini 0 yapabilirsiniz.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili ürün silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM Urunler WHERE UrunId=@id",
                new SQLiteParameter("@id", _urunId));

            Temizle();
            Listele();
        }

        private void Temizle()
        {
            _urunId = -1;
            txtAd.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            cmbKategori.SelectedIndex = -1;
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

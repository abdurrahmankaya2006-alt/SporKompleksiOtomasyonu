using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Üye listesi: ad, telefon ya da üye numarasıyla arama; üyelik durumu ve antrenörü gösterir.
    public class FrmUyeListesi : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private TextBox txtAra;
        private ComboBox cmbDurum;
        private DataGridView grid;
        private Label lblOzet;

        public FrmUyeListesi()
        {
            Text = "TORA GYM - Üye Listesi";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildTopPanel();
            BuildResultPanel();
            BuildBottomBar();
            Listele();
        }

        // ---------------- Üst panel: arama ve filtre ----------------
        private void BuildTopPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 945, 90), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(MakeLabel("Ad, telefon ya da üye no ile ara", 24, 12));
            txtAra = new TextBox
            {
                Bounds = new Rectangle(22, 38, 420, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtAra.TextChanged += (s, e) => Listele();
            p.Controls.Add(txtAra);

            p.Controls.Add(MakeLabel("Üyelik durumu", 480, 12));
            cmbDurum = new ComboBox
            {
                Bounds = new Rectangle(478, 38, 220, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDurum.Items.AddRange(new object[] { "Tümü", "Aktif", "Süresi bitmiş", "Üyeliği yok" });
            cmbDurum.SelectedIndex = 0;
            cmbDurum.SelectedIndexChanged += (s, e) => Listele();
            p.Controls.Add(cmbDurum);

            lblOzet = new Label
            {
                ForeColor = GymTheme.Orange,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(710, 38, 215, 32)
            };
            p.Controls.Add(lblOzet);
        }

        // ---------------- Sonuç paneli: tablo ----------------
        private void BuildResultPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 120, 945, 420), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 15, p.Width - 30, p.Height - 30),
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
            grid.Columns.Add("no", "Üye No");
            grid.Columns.Add("ad", "Ad Soyad");
            grid.Columns.Add("tel", "Telefon");
            grid.Columns.Add("yas", "Yaş");
            grid.Columns.Add("cinsiyet", "Cinsiyet");
            grid.Columns.Add("zaman", "Zamanlama");
            grid.Columns.Add("uyelik", "Üyelik");
            grid.Columns.Add("bitis", "Bitiş");
            grid.Columns.Add("antrenor", "Antrenör");
            grid.Columns["no"].FillWeight = 50;
            grid.Columns["yas"].FillWeight = 40;
            grid.Columns["cinsiyet"].FillWeight = 60;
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
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(10)
            };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            alt.Controls.Add(new Label(), 0, 0); // boşluk
            alt.Controls.Add(MakeBtn("Yenile", (s, e) => { txtAra.Clear(); cmbDurum.SelectedIndex = 0; Listele(); }), 1, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 2, 0);
            Controls.Add(alt);
        }

        // ---------------- Listeleme ----------------
        private void Listele()
        {
            if (grid == null || cmbDurum == null || lblOzet == null) return;

            string aranan = txtAra.Text.Trim();

            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad, IFNULL(u.Telefon, '') AS Telefon, u.DogumTarihi,
                         IFNULL(u.Cinsiyet, '') AS Cinsiyet, IFNULL(u.Zamanlama, '') AS Zamanlama,
                         k.Son AS Bitis, IFNULL(a.AdSoyad, '-') AS Antrenor
                  FROM Uyeler u
                  LEFT JOIN (SELECT UyeId, MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) k
                      ON k.UyeId = u.UyeId
                  LEFT JOIN UyeAntrenorler ua ON ua.UyeId = u.UyeId
                  LEFT JOIN Antrenorler a ON a.AntrenorId = ua.AntrenorId
                  WHERE u.AdSoyad LIKE @ara OR IFNULL(u.Telefon, '') LIKE @ara OR CAST(u.UyeId AS TEXT) = @tam
                  ORDER BY u.AdSoyad",
                new SQLiteParameter("@ara", "%" + aranan + "%"),
                new SQLiteParameter("@tam", aranan));

            string durumFiltre = cmbDurum.Text;
            int gosterilen = 0, aktifSayi = 0;

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                string durum;
                string bitisMetin = "-";
                DateTime bitis;
                if (r["Bitis"] != DBNull.Value &&
                    DateTime.TryParseExact(Convert.ToString(r["Bitis"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
                {
                    durum = bitis >= DateTime.Today ? "Aktif" : "Süresi bitmiş";
                    bitisMetin = bitis.ToString("dd.MM.yyyy");
                }
                else
                {
                    durum = "Üyeliği yok";
                }

                if (durum == "Aktif") aktifSayi++;
                if (durumFiltre != "Tümü" && durumFiltre != durum) continue;

                string yas = "-";
                DateTime dogum;
                if (DateTime.TryParseExact(Convert.ToString(r["DogumTarihi"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out dogum))
                {
                    int y = DateTime.Today.Year - dogum.Year;
                    if (dogum.Date > DateTime.Today.AddYears(-y)) y--;
                    yas = y.ToString();
                }

                int satir = grid.Rows.Add(
                    r["UyeId"].ToString(),
                    r["AdSoyad"].ToString(),
                    r["Telefon"].ToString(),
                    yas,
                    r["Cinsiyet"].ToString(),
                    r["Zamanlama"].ToString(),
                    durum,
                    bitisMetin,
                    r["Antrenor"].ToString());

                Color renk = durum == "Aktif" ? Color.LightGreen
                           : durum == "Süresi bitmiş" ? Color.IndianRed
                           : Color.LightGray;
                grid.Rows[satir].Cells["uyelik"].Style.ForeColor = renk;
                gosterilen++;
            }
            grid.ClearSelection();
            lblOzet.Text = gosterilen + " üye  |  Aktif: " + aktifSayi;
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

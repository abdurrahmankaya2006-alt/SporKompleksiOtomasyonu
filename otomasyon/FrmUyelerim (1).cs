using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Antrenörün kendi üyeleri: üyelik durumu, son giriş ve son BMI ile listelenir.
    public class FrmUyelerim : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private TextBox txtAra;
        private DataGridView grid;
        private Label lblOzet;

        public FrmUyelerim()
        {
            Text = "TORA GYM - Üyelerim";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            var ust = new Panel { Bounds = new Rectangle(20, 20, 945, 84), BackColor = Color.FromArgb(18, 18, 18) };
            ust.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, ust.Width - 3, ust.Height - 3);
            Controls.Add(ust);

            ust.Controls.Add(new Label
            {
                Text = "Ad ya da üye no ile ara",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(24, 10)
            });
            txtAra = new TextBox
            {
                Bounds = new Rectangle(22, 34, 400, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtAra.TextChanged += (s, e) => Listele();
            ust.Controls.Add(txtAra);

            lblOzet = new Label
            {
                ForeColor = GymTheme.Orange,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(450, 34, 470, 32)
            };
            ust.Controls.Add(lblOzet);

            var sonuc = new Panel { Bounds = new Rectangle(20, 114, 945, 426), BackColor = Color.FromArgb(18, 18, 18) };
            sonuc.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, sonuc.Width - 3, sonuc.Height - 3);
            Controls.Add(sonuc);

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 15, sonuc.Width - 30, sonuc.Height - 30),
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
            grid.Columns.Add("uyelik", "Üyelik");
            grid.Columns.Add("bitis", "Bitiş");
            grid.Columns.Add("giris", "Son Giriş");
            grid.Columns.Add("bmi", "Son BMI");
            grid.Columns["no"].FillWeight = 50;
            grid.Columns["yas"].FillWeight = 40;
            grid.Columns["bmi"].FillWeight = 55;
            sonuc.Controls.Add(grid);

            var alt = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = GymTheme.Black,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            alt.Controls.Add(new Label(), 0, 0);
            var kapat = new RoundedButton { Text = "Kapat", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            kapat.Click += (s, e) => Close();
            alt.Controls.Add(kapat, 1, 0);
            Controls.Add(alt);

            Listele();
        }

        private void Listele()
        {
            if (grid == null) return;
            string aranan = txtAra.Text.Trim();

            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad, IFNULL(u.Telefon, '') AS Telefon, u.DogumTarihi, k.Son AS Bitis,
                         (SELECT MAX(y.GirisZamani) FROM Yoklamalar y WHERE y.UyeId = u.UyeId) AS SonGiris,
                         (SELECT o.Bmi FROM Olcumler o WHERE o.UyeId = u.UyeId
                          ORDER BY o.Tarih DESC, o.OlcumId DESC LIMIT 1) AS Bmi
                  FROM UyeAntrenorler ua
                  INNER JOIN Uyeler u ON u.UyeId = ua.UyeId
                  LEFT JOIN (SELECT UyeId, MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) k ON k.UyeId = u.UyeId
                  WHERE ua.AntrenorId = @a AND (u.AdSoyad LIKE @ara OR CAST(u.UyeId AS TEXT) = @tam)
                  ORDER BY u.AdSoyad",
                new SQLiteParameter("@a", Oturum.AntrenorId),
                new SQLiteParameter("@ara", "%" + aranan + "%"),
                new SQLiteParameter("@tam", aranan));

            grid.Rows.Clear();
            int aktifSayi = 0;
            foreach (DataRow r in t.Rows)
            {
                string durum = "Yok";
                string bitisMetin = "-";
                Color renk = Color.LightGray;
                DateTime bitis;
                if (r["Bitis"] != DBNull.Value &&
                    DateTime.TryParseExact(Convert.ToString(r["Bitis"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
                {
                    bool aktif = bitis >= DateTime.Today;
                    durum = aktif ? "Aktif" : "Süresi bitmiş";
                    renk = aktif ? Color.LightGreen : Color.IndianRed;
                    bitisMetin = bitis.ToString("dd.MM.yyyy");
                    if (aktif) aktifSayi++;
                }

                string yas = "-";
                DateTime dogum;
                if (DateTime.TryParseExact(Convert.ToString(r["DogumTarihi"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out dogum))
                {
                    int y = DateTime.Today.Year - dogum.Year;
                    if (dogum.Date > DateTime.Today.AddYears(-y)) y--;
                    yas = y.ToString();
                }

                string giris = "-";
                DateTime g;
                if (r["SonGiris"] != DBNull.Value &&
                    DateTime.TryParseExact(Convert.ToString(r["SonGiris"]), "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out g))
                {
                    giris = g.ToString("dd.MM.yyyy");
                }

                string bmi = r["Bmi"] == DBNull.Value ? "-" : Convert.ToDouble(r["Bmi"]).ToString("0.0", TR);

                int satir = grid.Rows.Add(r["UyeId"].ToString(), r["AdSoyad"].ToString(), r["Telefon"].ToString(),
                                          yas, durum, bitisMetin, giris, bmi);
                grid.Rows[satir].Cells["uyelik"].Style.ForeColor = renk;
            }
            grid.ClearSelection();
            lblOzet.Text = t.Rows.Count + " üye  |  Aktif: " + aktifSayi;
        }
    }
}

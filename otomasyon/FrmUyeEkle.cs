using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace otomasyon
{
    // Yeni üye kaydı: bilgileri kontrol eder, aynı kişinin iki kez eklenmesini engeller.
    public class FrmUyeEkle : Form
    {
        private TextBox txtAd, txtTelefon;
        private DateTimePicker dtpDogum;
        private ComboBox cmbCinsiyet, cmbZamanlama;
        private DataGridView grid;
        private Label lblBilgi;

        public FrmUyeEkle()
        {
            Text = "TORA GYM - Yeni Üye";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            SonEklenenleriYukle();
        }

        // ---------------- Sol panel: üye formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "YENİ ÜYE",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Ad Soyad", 32, 54));
            txtAd = MakeTextBox(30, 76, 380);
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Telefon", 32, 118));
            txtTelefon = MakeTextBox(30, 140, 180);
            p.Controls.Add(txtTelefon);

            p.Controls.Add(MakeLabel("Doğum tarihi", 232, 118));
            dtpDogum = new DateTimePicker
            {
                Bounds = new Rectangle(230, 140, 180, 30),
                Font = new Font("Segoe UI", 12F),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today.AddYears(-25)
            };
            p.Controls.Add(dtpDogum);

            p.Controls.Add(MakeLabel("Cinsiyet", 32, 182));
            cmbCinsiyet = MakeCombo(30, 204, 180);
            cmbCinsiyet.Items.AddRange(new object[] { "Erkek", "Kadın" });
            p.Controls.Add(cmbCinsiyet);

            p.Controls.Add(MakeLabel("Tercih edilen saat", 232, 182));
            cmbZamanlama = MakeCombo(230, 204, 180);
            cmbZamanlama.Items.AddRange(new object[]
            {
                "Sabah (06:00-12:00)", "Öğle (12:00-17:00)", "Akşam (17:00-23:00)", "Serbest (Tüm gün)"
            });
            p.Controls.Add(cmbZamanlama);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 256, 400, 70)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Üyelik ve ödeme için kaydın ardından 'Ödeme' ekranını kullanın." + Environment.NewLine +
                       "Üye numarası kayıttan sonra gösterilir ve sağdaki listede görünür.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 350, 400, 60)
            });
        }

        // ---------------- Sağ panel: son eklenen üyeler ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "SON EKLENEN ÜYELER",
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
            grid.Columns.Add("no", "Üye No");
            grid.Columns.Add("ad", "Ad Soyad");
            grid.Columns.Add("tel", "Telefon");
            grid.Columns["no"].FillWeight = 40;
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
            alt.Controls.Add(MakeBtn("Kaydet", (s, e) => Kaydet()), 1, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 2, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 3, 0);
            Controls.Add(alt);
        }

        // ---------------- İş mantığı ----------------
        private static string SadeceRakam(string metin)
        {
            var sb = new StringBuilder();
            foreach (char c in metin)
            {
                if (char.IsDigit(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        private void SonEklenenleriYukle()
        {
            DataTable t = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad, IFNULL(Telefon, '') AS Telefon FROM Uyeler ORDER BY UyeId DESC LIMIT 15");

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                grid.Rows.Add(r["UyeId"].ToString(), r["AdSoyad"].ToString(), r["Telefon"].ToString());
            }
            grid.ClearSelection();
        }

        private void Kaydet()
        {
            lblBilgi.Text = "";

            // --- Ad Soyad ---
            string ad = string.Join(" ", txtAd.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            string[] kelimeler = ad.Split(' ');
            if (ad == "" || kelimeler.Length < 2 || kelimeler[0].Length < 2 || kelimeler[kelimeler.Length - 1].Length < 2)
            {
                lblBilgi.Text = "Ad ve soyadı birlikte yazın (örnek: Ayşe Demir).";
                return;
            }
            if (ad.Length > 60)
            {
                lblBilgi.Text = "Ad soyad en fazla 60 karakter olabilir.";
                return;
            }
            foreach (char c in ad)
            {
                if (char.IsDigit(c))
                {
                    lblBilgi.Text = "Ad soyad rakam içeremez.";
                    return;
                }
            }

            // --- Telefon ---
            string telefon = SadeceRakam(txtTelefon.Text);
            if (telefon.Length < 10 || telefon.Length > 11)
            {
                lblBilgi.Text = "Telefon 10-11 haneli olmalı (örnek: 0555 123 45 67).";
                return;
            }

            // --- Doğum tarihi ---
            DateTime dogum = dtpDogum.Value.Date;
            int yas = DateTime.Today.Year - dogum.Year;
            if (dogum > DateTime.Today.AddYears(-yas)) yas--;
            if (yas < 5 || yas > 100)
            {
                lblBilgi.Text = "Doğum tarihi geçerli görünmüyor (yaş 5-100 arasında olmalı).";
                return;
            }

            // --- Seçimler ---
            if (cmbCinsiyet.SelectedIndex == -1 || cmbZamanlama.SelectedIndex == -1)
            {
                lblBilgi.Text = "Cinsiyet ve tercih edilen saati seçin.";
                return;
            }

            // --- Aynı kişi iki kez eklenmesin ---
            DataTable ayniTel = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad FROM Uyeler WHERE Telefon=@t LIMIT 1",
                new SQLiteParameter("@t", telefon));
            if (ayniTel.Rows.Count > 0)
            {
                lblBilgi.Text = "Bu telefon numarası zaten kayıtlı: " + ayniTel.Rows[0]["AdSoyad"] +
                                " (Üye No " + ayniTel.Rows[0]["UyeId"] + ").";
                return;
            }

            string dogumMetni = dogum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            DataTable ayniKisi = Veritabani.Sorgula(
                "SELECT UyeId FROM Uyeler WHERE AdSoyad=@a COLLATE NOCASE AND DogumTarihi=@d LIMIT 1",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@d", dogumMetni));
            if (ayniKisi.Rows.Count > 0)
            {
                lblBilgi.Text = "Aynı ad ve doğum tarihli bir üye zaten var (Üye No " +
                                ayniKisi.Rows[0]["UyeId"] + ").";
                return;
            }

            // --- Kayıt ---
            try
            {
                Veritabani.Calistir(
                    "INSERT INTO Uyeler (AdSoyad, Telefon, DogumTarihi, Cinsiyet, AylikTutar, Zamanlama) " +
                    "VALUES (@a, @t, @d, @c, 0, @z)",
                    new SQLiteParameter("@a", ad),
                    new SQLiteParameter("@t", telefon),
                    new SQLiteParameter("@d", dogumMetni),
                    new SQLiteParameter("@c", cmbCinsiyet.Text),
                    new SQLiteParameter("@z", cmbZamanlama.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataTable yeni = Veritabani.Sorgula("SELECT MAX(UyeId) FROM Uyeler");
            string uyeNo = Convert.ToString(yeni.Rows[0][0]);

            MessageBox.Show(
                ad + " kaydedildi." + Environment.NewLine + "Üye No: " + uyeNo,
                "Üye Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            SonEklenenleriYukle();
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtTelefon.Clear();
            dtpDogum.Value = DateTime.Today.AddYears(-25);
            cmbCinsiyet.SelectedIndex = -1;
            cmbZamanlama.SelectedIndex = -1;
            lblBilgi.Text = "";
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

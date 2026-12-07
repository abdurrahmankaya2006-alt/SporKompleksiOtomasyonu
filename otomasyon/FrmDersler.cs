using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Ders programı: grup derslerini (yoga, pilates...) gün, saat, antrenör ve kontenjanla tanımlar.
    public class FrmDersler : Form
    {
        private static readonly string[] Gunler =
            { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };

        private class AntrenorOge
        {
            public int Id;
            public string Ad;
            public override string ToString() { return Ad; }
        }

        private TextBox txtAd, txtSaat;
        private ComboBox cmbAntrenor, cmbGun;
        private NumericUpDown nudKontenjan;
        private DataGridView grid;
        private Label lblBilgi;
        private int _dersId = -1;

        public FrmDersler()
        {
            Text = "TORA GYM - Ders Programı";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            AntrenorleriYukle();
            Listele();
        }

        // ---------------- Sol panel: ders formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "DERS BİLGİSİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Ders adı (örnek: Pilates, Yoga, Crossfit)", 32, 54));
            txtAd = MakeTextBox(30, 76, 380);
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Antrenör", 32, 118));
            cmbAntrenor = MakeCombo(30, 140, 380);
            p.Controls.Add(cmbAntrenor);

            p.Controls.Add(MakeLabel("Gün", 32, 182));
            cmbGun = MakeCombo(30, 204, 180);
            cmbGun.Items.AddRange(Gunler);
            p.Controls.Add(cmbGun);

            p.Controls.Add(MakeLabel("Saat (SS:DD, örnek 18:30)", 232, 182));
            txtSaat = MakeTextBox(230, 204, 180);
            txtSaat.Text = "18:00";
            p.Controls.Add(txtSaat);

            p.Controls.Add(MakeLabel("Kontenjan (kişi)", 32, 246));
            nudKontenjan = new NumericUpDown
            {
                Bounds = new Rectangle(30, 268, 130, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 200,
                Value = 15,
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(nudKontenjan);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 318, 400, 50)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Ders her hafta seçilen gün ve saatte yapılır." + Environment.NewLine +
                       "Üyeleri derse yazmak için 'Ders Kaydı' ekranını kullanın." + Environment.NewLine +
                       "Güncellemek için sağdaki tablodan bir ders seçin.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 390, 400, 80)
            });
        }

        // ---------------- Sağ panel: ders tablosu ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "DERSLER",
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
            grid.Columns.Add("ad", "Ders");
            grid.Columns.Add("gun", "Gün");
            grid.Columns.Add("saat", "Saat");
            grid.Columns.Add("antrenor", "Antrenör");
            grid.Columns.Add("kontenjan", "Kont.");
            grid.Columns.Add("antrenorid", "AntrenorId");
            grid.Columns["id"].Visible = false;
            grid.Columns["antrenorid"].Visible = false;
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

        // ---------------- Veri ----------------
        private void AntrenorleriYukle()
        {
            cmbAntrenor.Items.Clear();
            DataTable t = Veritabani.Sorgula("SELECT AntrenorId, AdSoyad FROM Antrenorler ORDER BY AdSoyad");
            foreach (DataRow r in t.Rows)
            {
                cmbAntrenor.Items.Add(new AntrenorOge
                {
                    Id = Convert.ToInt32(r["AntrenorId"]),
                    Ad = r["AdSoyad"].ToString()
                });
            }
            if (t.Rows.Count == 0)
            {
                lblBilgi.Text = "Önce 'Antrenörler' ekranından bir antrenör ekleyin.";
            }
        }

        private void Listele()
        {
            DataTable t = Veritabani.Sorgula(
                @"SELECT d.DersId, d.Ad, d.Gun, d.Saat, d.Kontenjan, d.AntrenorId, IFNULL(a.AdSoyad, '-') AS Antrenor
                  FROM Dersler d
                  LEFT JOIN Antrenorler a ON a.AntrenorId = d.AntrenorId
                  ORDER BY CASE d.Gun
                      WHEN 'Pazartesi' THEN 1 WHEN 'Salı' THEN 2 WHEN 'Çarşamba' THEN 3
                      WHEN 'Perşembe' THEN 4 WHEN 'Cuma' THEN 5 WHEN 'Cumartesi' THEN 6
                      ELSE 7 END, d.Saat");

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                grid.Rows.Add(
                    r["DersId"].ToString(),
                    r["Ad"].ToString(),
                    r["Gun"].ToString(),
                    r["Saat"].ToString(),
                    r["Antrenor"].ToString(),
                    r["Kontenjan"].ToString(),
                    Convert.ToString(r["AntrenorId"]));
            }
            grid.ClearSelection();

            if (_dersId != -1)
            {
                foreach (DataGridViewRow satir in grid.Rows)
                {
                    if (Convert.ToInt32(satir.Cells["id"].Value) == _dersId)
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

            _dersId = Convert.ToInt32(satir.Cells["id"].Value);
            txtAd.Text = satir.Cells["ad"].Value.ToString();
            cmbGun.SelectedIndex = cmbGun.FindStringExact(satir.Cells["gun"].Value.ToString());
            txtSaat.Text = satir.Cells["saat"].Value.ToString();
            nudKontenjan.Value = Convert.ToDecimal(satir.Cells["kontenjan"].Value);

            cmbAntrenor.SelectedIndex = -1;
            string antrenorId = Convert.ToString(satir.Cells["antrenorid"].Value);
            for (int i = 0; i < cmbAntrenor.Items.Count; i++)
            {
                var oge = (AntrenorOge)cmbAntrenor.Items[i];
                if (oge.Id.ToString() == antrenorId)
                {
                    cmbAntrenor.SelectedIndex = i;
                    break;
                }
            }
            lblBilgi.Text = "";
        }

        // ---------------- İşlemler ----------------
        // Formu kontrol eder; saat metnini "SS:DD" biçimine çevirir.
        private bool Dogrula(out string saat, out int antrenorId)
        {
            saat = "";
            antrenorId = -1;
            lblBilgi.Text = "";

            if (txtAd.Text.Trim() == "")
            {
                lblBilgi.Text = "Ders adı boş olamaz.";
                return false;
            }
            var antrenor = cmbAntrenor.SelectedItem as AntrenorOge;
            if (antrenor == null)
            {
                lblBilgi.Text = "Antrenör seçin (listede yoksa önce 'Antrenörler' ekranından ekleyin).";
                return false;
            }
            antrenorId = antrenor.Id;

            if (cmbGun.SelectedIndex == -1)
            {
                lblBilgi.Text = "Gün seçin.";
                return false;
            }

            DateTime zaman;
            if (!DateTime.TryParseExact(txtSaat.Text.Trim(), new[] { "HH:mm", "H:mm" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out zaman))
            {
                lblBilgi.Text = "Saat SS:DD biçiminde olmalı (örnek: 18:30).";
                return false;
            }
            saat = zaman.ToString("HH:mm", CultureInfo.InvariantCulture);

            // Aynı antrenörün aynı gün ve saatte başka dersi olmasın
            DataTable cakisma = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Dersler WHERE AntrenorId=@a AND Gun=@g AND Saat=@s AND DersId<>@id",
                new SQLiteParameter("@a", antrenorId),
                new SQLiteParameter("@g", cmbGun.Text),
                new SQLiteParameter("@s", saat),
                new SQLiteParameter("@id", _dersId));
            if (Convert.ToInt32(cakisma.Rows[0][0]) > 0)
            {
                lblBilgi.Text = "Bu antrenörün " + cmbGun.Text + " günü " + saat + " saatinde başka bir dersi var.";
                return false;
            }
            return true;
        }

        private void Ekle()
        {
            string saat;
            int antrenorId;
            if (!Dogrula(out saat, out antrenorId)) return;

            Veritabani.Calistir(
                "INSERT INTO Dersler (Ad, AntrenorId, Gun, Saat, Kontenjan) VALUES (@a, @an, @g, @s, @k)",
                new SQLiteParameter("@a", txtAd.Text.Trim()),
                new SQLiteParameter("@an", antrenorId),
                new SQLiteParameter("@g", cmbGun.Text),
                new SQLiteParameter("@s", saat),
                new SQLiteParameter("@k", (int)nudKontenjan.Value));

            MessageBox.Show("Ders eklendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (_dersId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir ders seçin.";
                return;
            }

            string saat;
            int antrenorId;
            if (!Dogrula(out saat, out antrenorId)) return;

            Veritabani.Calistir(
                "UPDATE Dersler SET Ad=@a, AntrenorId=@an, Gun=@g, Saat=@s, Kontenjan=@k WHERE DersId=@id",
                new SQLiteParameter("@a", txtAd.Text.Trim()),
                new SQLiteParameter("@an", antrenorId),
                new SQLiteParameter("@g", cmbGun.Text),
                new SQLiteParameter("@s", saat),
                new SQLiteParameter("@k", (int)nudKontenjan.Value),
                new SQLiteParameter("@id", _dersId));

            MessageBox.Show("Ders güncellendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void Sil()
        {
            if (_dersId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir ders seçin.";
                return;
            }

            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            DataTable gelecek = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Rezervasyonlar WHERE DersId=@id AND Tarih >= @b",
                new SQLiteParameter("@id", _dersId),
                new SQLiteParameter("@b", bugun));
            int sayi = Convert.ToInt32(gelecek.Rows[0][0]);
            if (sayi > 0)
            {
                MessageBox.Show(
                    "Bu derse bugün ve sonrası için " + sayi + " rezervasyon var." + Environment.NewLine +
                    "Önce 'Ders Kaydı' ekranından rezervasyonları iptal edin.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili ders silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            // Geçmiş tarihli rezervasyonlar da derse bağlı olduğu için önce onlar silinir
            Veritabani.Calistir("DELETE FROM Rezervasyonlar WHERE DersId=@id", new SQLiteParameter("@id", _dersId));
            Veritabani.Calistir("DELETE FROM Dersler WHERE DersId=@id", new SQLiteParameter("@id", _dersId));

            Temizle();
            Listele();
        }

        private void Temizle()
        {
            _dersId = -1;
            txtAd.Clear();
            cmbAntrenor.SelectedIndex = -1;
            cmbGun.SelectedIndex = -1;
            txtSaat.Text = "18:00";
            nudKontenjan.Value = 15;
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

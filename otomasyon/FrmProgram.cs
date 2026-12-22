using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Antrenman programı: üyeye gün, hareket, set ve tekrar atar; programı günlere göre listeler.
    public class FrmProgram : Form
    {
        private static readonly string[] Gunler =
            { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };

        private TextBox txtUyeNo, txtAd;
        private ComboBox cmbGun, cmbHareket;
        private NumericUpDown nudSet, nudTekrar;
        private Label lblAntrenor, lblBilgi, lblSayi;
        private DataGridView grid;

        private int _uyeId = -1;
        private int _antrenorId = -1;

        public FrmProgram()
        {
            Text = "TORA GYM - Antrenman Programı";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            Temizle();
        }

        // ---------------- Sol panel: program formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "PROGRAM EKLE",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Üye No / Ad", 32, 54));
            txtUyeNo = MakeTextBox(30, 76, 250);
            txtUyeNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UyeAra(); }
            };
            p.Controls.Add(txtUyeNo);

            var btnAra = new RoundedButton { Text = "Üye Ara", Bounds = new Rectangle(295, 74, 115, 34) };
            btnAra.BackColor = p.BackColor;
            btnAra.Click += (s, e) => UyeAra();
            p.Controls.Add(btnAra);

            p.Controls.Add(MakeLabel("Ad Soyad", 32, 118));
            txtAd = MakeTextBox(30, 140, 380);
            txtAd.ReadOnly = true;
            p.Controls.Add(txtAd);

            lblAntrenor = new Label
            {
                ForeColor = Color.LightGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                Bounds = new Rectangle(32, 176, 380, 24)
            };
            p.Controls.Add(lblAntrenor);

            p.Controls.Add(MakeLabel("Gün", 32, 208));
            cmbGun = new ComboBox
            {
                Bounds = new Rectangle(30, 230, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGun.Items.AddRange(Gunler);
            p.Controls.Add(cmbGun);

            p.Controls.Add(MakeLabel("Hareket (listeden seçin ya da yazın)", 32, 272));
            cmbHareket = new ComboBox
            {
                Bounds = new Rectangle(30, 294, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            cmbHareket.Items.AddRange(new object[]
            {
                "Bench Press", "Incline Dumbbell Press", "Squat", "Leg Press", "Deadlift",
                "Lat Pulldown", "Barbell Row", "Shoulder Press", "Bicep Curl", "Triceps Pushdown",
                "Plank", "Koşu Bandı", "Bisiklet"
            });
            p.Controls.Add(cmbHareket);

            p.Controls.Add(MakeLabel("Set", 32, 336));
            nudSet = new NumericUpDown
            {
                Bounds = new Rectangle(30, 358, 110, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 10,
                Value = 3,
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(nudSet);

            p.Controls.Add(MakeLabel("Tekrar", 157, 336));
            nudTekrar = new NumericUpDown
            {
                Bounds = new Rectangle(155, 358, 110, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                Minimum = 1,
                Maximum = 100,
                Value = 10,
                BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(nudTekrar);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 402, 400, 44)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Aynı güne istediğiniz kadar hareket ekleyebilirsiniz.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 462, 400, 26)
            });
        }

        // ---------------- Sağ panel: üyenin programı ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜYENİN PROGRAMI",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 52, p.Width - 30, 405),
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
            grid.Columns.Add("gun", "Gün");
            grid.Columns.Add("hareket", "Hareket");
            grid.Columns.Add("setrep", "Set x Tekrar");
            grid.Columns["id"].Visible = false;
            p.Controls.Add(grid);

            lblSayi = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 466, p.Width - 30, 32)
            };
            p.Controls.Add(lblSayi);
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
            alt.Controls.Add(MakeBtn("Hareketi Ekle", (s, e) => HareketEkle()), 1, 0);
            alt.Controls.Add(MakeBtn("Seçiliyi Sil", (s, e) => SeciliyiSil()), 2, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 3, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 4, 0);
            Controls.Add(alt);
        }

        // ---------------- İş mantığı ----------------
        private void UyeAra()
        {
            lblBilgi.Text = "";
            _uyeId = -1;
            _antrenorId = -1;
            txtAd.Clear();
            lblAntrenor.Text = "";
            grid.Rows.Clear();
            lblSayi.Text = "";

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
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE UyeId=@id" + Oturum.UyeFiltre("Uyeler"),
                    new SQLiteParameter("@id", no));
            }
            else
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE AdSoyad LIKE @ad" + Oturum.UyeFiltre("Uyeler") + " ORDER BY AdSoyad",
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

            DataTable antrenor = Veritabani.Sorgula(
                @"SELECT a.AntrenorId, a.AdSoyad
                  FROM UyeAntrenorler ua
                  INNER JOIN Antrenorler a ON a.AntrenorId = ua.AntrenorId
                  WHERE ua.UyeId = @u",
                new SQLiteParameter("@u", _uyeId));

            if (antrenor.Rows.Count > 0)
            {
                _antrenorId = Convert.ToInt32(antrenor.Rows[0]["AntrenorId"]);
                lblAntrenor.ForeColor = Color.LightGreen;
                lblAntrenor.Text = "Antrenörü: " + antrenor.Rows[0]["AdSoyad"];
            }
            else
            {
                lblAntrenor.ForeColor = Color.LightGray;
                lblAntrenor.Text = "Henüz antrenör atanmamış.";
            }

            ProgramiYukle();
        }

        private void ProgramiYukle()
        {
            grid.Rows.Clear();
            if (_uyeId == -1)
            {
                lblSayi.Text = "";
                return;
            }

            DataTable t = Veritabani.Sorgula(
                @"SELECT ProgramId, Gun, Hareket, SetSayisi, Tekrar
                  FROM AntrenmanProgramlari
                  WHERE UyeId = @u
                  ORDER BY CASE Gun
                      WHEN 'Pazartesi' THEN 1 WHEN 'Salı' THEN 2 WHEN 'Çarşamba' THEN 3
                      WHEN 'Perşembe' THEN 4 WHEN 'Cuma' THEN 5 WHEN 'Cumartesi' THEN 6
                      ELSE 7 END, ProgramId",
                new SQLiteParameter("@u", _uyeId));

            var gunSeti = new HashSet<string>();
            foreach (DataRow r in t.Rows)
            {
                string gun = r["Gun"].ToString();
                gunSeti.Add(gun);
                grid.Rows.Add(
                    r["ProgramId"].ToString(),
                    gun,
                    r["Hareket"].ToString(),
                    r["SetSayisi"] + " x " + r["Tekrar"]);
            }
            grid.ClearSelection();
            lblSayi.Text = "Toplam " + t.Rows.Count + " hareket, " + gunSeti.Count + " gün";
        }

        private void HareketEkle()
        {
            lblBilgi.Text = "";
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }
            if (cmbGun.SelectedIndex == -1)
            {
                lblBilgi.Text = "Gün seçin.";
                return;
            }

            string hareket = cmbHareket.Text.Trim();
            if (hareket == "")
            {
                lblBilgi.Text = "Hareket adı boş olamaz.";
                return;
            }
            if (hareket.Length > 60)
            {
                lblBilgi.Text = "Hareket adı en fazla 60 karakter olabilir.";
                return;
            }

            DataTable ayni = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM AntrenmanProgramlari " +
                "WHERE UyeId=@u AND Gun=@g AND Hareket=@h COLLATE NOCASE",
                new SQLiteParameter("@u", _uyeId),
                new SQLiteParameter("@g", cmbGun.Text),
                new SQLiteParameter("@h", hareket));
            if (Convert.ToInt32(ayni.Rows[0][0]) > 0)
            {
                lblBilgi.Text = "Bu hareket " + cmbGun.Text + " gününe zaten eklenmiş.";
                return;
            }

            object antrenor = _antrenorId == -1 ? (object)DBNull.Value : (object)_antrenorId;

            Veritabani.Calistir(
                "INSERT INTO AntrenmanProgramlari (UyeId, AntrenorId, Gun, Hareket, SetSayisi, Tekrar) " +
                "VALUES (@u, @a, @g, @h, @s, @t)",
                new SQLiteParameter("@u", _uyeId),
                new SQLiteParameter("@a", antrenor),
                new SQLiteParameter("@g", cmbGun.Text),
                new SQLiteParameter("@h", hareket),
                new SQLiteParameter("@s", (int)nudSet.Value),
                new SQLiteParameter("@t", (int)nudTekrar.Value));

            cmbHareket.Text = "";
            ProgramiYukle();
        }

        private void SeciliyiSil()
        {
            lblBilgi.Text = "";
            if (grid.SelectedRows.Count == 0)
            {
                lblBilgi.Text = "Önce sağdaki tablodan bir hareket seçin.";
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili hareket programdan silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            int id = Convert.ToInt32(grid.SelectedRows[0].Cells["id"].Value);
            Veritabani.Calistir("DELETE FROM AntrenmanProgramlari WHERE ProgramId=@id",
                new SQLiteParameter("@id", id));
            ProgramiYukle();
        }

        private void Temizle()
        {
            _uyeId = -1;
            _antrenorId = -1;
            txtUyeNo.Clear();
            txtAd.Clear();
            lblAntrenor.Text = "";
            cmbGun.SelectedIndex = -1;
            cmbHareket.Text = "";
            nudSet.Value = 3;
            nudTekrar.Value = 10;
            lblBilgi.Text = "";
            grid.Rows.Clear();
            lblSayi.Text = "";
            txtUyeNo.Focus();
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

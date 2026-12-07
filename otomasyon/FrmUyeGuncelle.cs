using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace otomasyon
{
    // Üye güncelle / sil: listeden üye seçilir, bilgileri düzenlenir. Kaydı olan üye silinemez.
    public class FrmUyeGuncelle : Form
    {
        // Üyeye bağlı kayıtların tutulduğu tablolar (silme korumasında kullanılır)
        private static readonly string[,] BagliTablolar =
        {
            { "Odemeler", "ödeme" },
            { "Uyelikler", "üyelik" },
            { "Yoklamalar", "giriş (yoklama)" },
            { "Olcumler", "ölçüm" },
            { "Rezervasyonlar", "ders rezervasyonu" },
            { "AntrenmanProgramlari", "antrenman programı hareketi" }
        };

        private TextBox txtAra, txtAd, txtTelefon;
        private DateTimePicker dtpDogum;
        private ComboBox cmbCinsiyet, cmbZamanlama;
        private DataGridView grid;
        private Label lblSecili, lblBilgi;
        private int _uyeId = -1;

        public FrmUyeGuncelle()
        {
            Text = "TORA GYM - Üye Güncelle / Sil";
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
            Listele();
        }

        // ---------------- Sol panel: üye formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜYE BİLGİSİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            lblSecili = new Label
            {
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 50, 400, 28)
            };
            p.Controls.Add(lblSecili);

            p.Controls.Add(MakeLabel("Ad Soyad", 32, 90));
            txtAd = MakeTextBox(30, 112, 380);
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Telefon", 32, 154));
            txtTelefon = MakeTextBox(30, 176, 180);
            p.Controls.Add(txtTelefon);

            p.Controls.Add(MakeLabel("Doğum tarihi", 232, 154));
            dtpDogum = new DateTimePicker
            {
                Bounds = new Rectangle(230, 176, 180, 30),
                Font = new Font("Segoe UI", 12F),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today.AddYears(-25)
            };
            p.Controls.Add(dtpDogum);

            p.Controls.Add(MakeLabel("Cinsiyet", 32, 218));
            cmbCinsiyet = MakeCombo(30, 240, 180);
            cmbCinsiyet.Items.AddRange(new object[] { "Erkek", "Kadın" });
            p.Controls.Add(cmbCinsiyet);

            p.Controls.Add(MakeLabel("Tercih edilen saat", 232, 218));
            cmbZamanlama = MakeCombo(230, 240, 180);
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
                Bounds = new Rectangle(20, 292, 400, 90)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Sağdaki listeden bir üye seçin, bilgileri burada düzenleyin." + Environment.NewLine +
                       "Ödemesi, girişi, ölçümü ya da rezervasyonu olan üye silinemez.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 410, 400, 60)
            });
        }

        // ---------------- Sağ panel: üye listesi ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜYELER",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Ad, telefon ya da üye no ile ara", 17, 50));
            txtAra = new TextBox
            {
                Bounds = new Rectangle(15, 72, p.Width - 30, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtAra.TextChanged += (s, e) => Listele();
            p.Controls.Add(txtAra);

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 112, p.Width - 30, 390),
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
            grid.Columns.Add("durum", "Üyelik");
            grid.Columns["no"].FillWeight = 45;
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

            alt.Controls.Add(new Label(), 0, 0); // boşluk
            alt.Controls.Add(MakeBtn("Güncelle", (s, e) => Guncelle()), 1, 0);
            alt.Controls.Add(MakeBtn("Sil", (s, e) => Sil()), 2, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 3, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 4, 0);
            Controls.Add(alt);
        }

        // ---------------- Listeleme ve seçim ----------------
        private void Listele()
        {
            if (grid == null) return;

            string aranan = txtAra.Text.Trim();
            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad, IFNULL(u.Telefon, '') AS Telefon, k.Son AS Bitis
                  FROM Uyeler u
                  LEFT JOIN (SELECT UyeId, MAX(Bitis) AS Son FROM Uyelikler GROUP BY UyeId) k
                      ON k.UyeId = u.UyeId
                  WHERE u.AdSoyad LIKE @ara OR IFNULL(u.Telefon, '') LIKE @ara OR CAST(u.UyeId AS TEXT) = @tam
                  ORDER BY u.AdSoyad",
                new SQLiteParameter("@ara", "%" + aranan + "%"),
                new SQLiteParameter("@tam", aranan));

            grid.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                string durum = "Yok";
                Color renk = Color.LightGray;
                DateTime bitis;
                if (r["Bitis"] != DBNull.Value &&
                    DateTime.TryParseExact(Convert.ToString(r["Bitis"]), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
                {
                    bool aktif = bitis >= DateTime.Today;
                    durum = aktif ? "Aktif" : "Bitti";
                    renk = aktif ? Color.LightGreen : Color.IndianRed;
                }

                int satir = grid.Rows.Add(
                    r["UyeId"].ToString(), r["AdSoyad"].ToString(), r["Telefon"].ToString(), durum);
                grid.Rows[satir].Cells["durum"].Style.ForeColor = renk;
            }
            grid.ClearSelection();

            if (_uyeId != -1)
            {
                foreach (DataGridViewRow satir in grid.Rows)
                {
                    if (Convert.ToInt32(satir.Cells["no"].Value) == _uyeId)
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
            int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["no"].Value);

            DataTable t = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad, Telefon, DogumTarihi, Cinsiyet, Zamanlama FROM Uyeler WHERE UyeId=@id",
                new SQLiteParameter("@id", id));
            if (t.Rows.Count == 0) return;

            DataRow r = t.Rows[0];
            _uyeId = Convert.ToInt32(r["UyeId"]);
            lblSecili.ForeColor = GymTheme.Orange;
            lblSecili.Text = "Seçili üye: No " + _uyeId;
            txtAd.Text = Convert.ToString(r["AdSoyad"]);
            txtTelefon.Text = Convert.ToString(r["Telefon"]);

            DateTime dogum;
            if (DateTime.TryParseExact(Convert.ToString(r["DogumTarihi"]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out dogum) &&
                dogum <= DateTime.Today)
            {
                dtpDogum.Value = dogum;
            }
            cmbCinsiyet.SelectedIndex = cmbCinsiyet.FindStringExact(Convert.ToString(r["Cinsiyet"]));
            cmbZamanlama.SelectedIndex = cmbZamanlama.FindStringExact(Convert.ToString(r["Zamanlama"]));
            lblBilgi.Text = "";
        }

        // ---------------- Güncelleme ----------------
        private static string SadeceRakam(string metin)
        {
            var sb = new StringBuilder();
            foreach (char c in metin)
            {
                if (char.IsDigit(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        private void Guncelle()
        {
            lblBilgi.Text = "";
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce sağdaki listeden bir üye seçin.";
                return;
            }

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

            string telefon = SadeceRakam(txtTelefon.Text);
            if (telefon.Length < 10 || telefon.Length > 11)
            {
                lblBilgi.Text = "Telefon 10-11 haneli olmalı (örnek: 0555 123 45 67).";
                return;
            }

            DateTime dogum = dtpDogum.Value.Date;
            int yas = DateTime.Today.Year - dogum.Year;
            if (dogum > DateTime.Today.AddYears(-yas)) yas--;
            if (yas < 5 || yas > 100)
            {
                lblBilgi.Text = "Doğum tarihi geçerli görünmüyor (yaş 5-100 arasında olmalı).";
                return;
            }

            if (cmbCinsiyet.SelectedIndex == -1 || cmbZamanlama.SelectedIndex == -1)
            {
                lblBilgi.Text = "Cinsiyet ve tercih edilen saati seçin.";
                return;
            }

            DataTable ayniTel = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad FROM Uyeler WHERE Telefon=@t AND UyeId<>@id LIMIT 1",
                new SQLiteParameter("@t", telefon),
                new SQLiteParameter("@id", _uyeId));
            if (ayniTel.Rows.Count > 0)
            {
                lblBilgi.Text = "Bu telefon numarası başka bir üyede kayıtlı: " + ayniTel.Rows[0]["AdSoyad"] +
                                " (Üye No " + ayniTel.Rows[0]["UyeId"] + ").";
                return;
            }

            string dogumMetni = dogum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            DataTable ayniKisi = Veritabani.Sorgula(
                "SELECT UyeId FROM Uyeler WHERE AdSoyad=@a COLLATE NOCASE AND DogumTarihi=@d AND UyeId<>@id LIMIT 1",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@d", dogumMetni),
                new SQLiteParameter("@id", _uyeId));
            if (ayniKisi.Rows.Count > 0)
            {
                lblBilgi.Text = "Aynı ad ve doğum tarihli başka bir üye var (Üye No " +
                                ayniKisi.Rows[0]["UyeId"] + ").";
                return;
            }

            try
            {
                Veritabani.Calistir(
                    "UPDATE Uyeler SET AdSoyad=@a, Telefon=@t, DogumTarihi=@d, Cinsiyet=@c, Zamanlama=@z WHERE UyeId=@id",
                    new SQLiteParameter("@a", ad),
                    new SQLiteParameter("@t", telefon),
                    new SQLiteParameter("@d", dogumMetni),
                    new SQLiteParameter("@c", cmbCinsiyet.Text),
                    new SQLiteParameter("@z", cmbZamanlama.Text),
                    new SQLiteParameter("@id", _uyeId));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye güncellenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtAd.Text = ad;
            txtTelefon.Text = telefon;
            MessageBox.Show("Üye bilgileri güncellendi.", "TORA GYM",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        // ---------------- Silme (koruma ile) ----------------
        private void Sil()
        {
            lblBilgi.Text = "";
            if (Oturum.Rol != "Admin")
            {
                lblBilgi.Text = "Üye silme yetkisi yalnızca yöneticidedir.";
                return;
            }
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce sağdaki listeden bir üye seçin.";
                return;
            }

            var kayitlar = new StringBuilder();
            for (int i = 0; i < BagliTablolar.GetLength(0); i++)
            {
                DataTable sayi = Veritabani.Sorgula(
                    "SELECT COUNT(*) FROM " + BagliTablolar[i, 0] + " WHERE UyeId=@id",
                    new SQLiteParameter("@id", _uyeId));
                int adet = Convert.ToInt32(sayi.Rows[0][0]);
                if (adet > 0)
                {
                    kayitlar.AppendLine("- " + adet + " " + BagliTablolar[i, 1]);
                }
            }

            if (kayitlar.Length > 0)
            {
                MessageBox.Show(
                    "Bu üyenin kayıtları var, silinemez:" + Environment.NewLine + kayitlar +
                    Environment.NewLine + "Geçmiş kayıtların bozulmaması için üye silinmez.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                txtAd.Text + " (Üye No " + _uyeId + ") silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            // Antrenör ataması tek başına silmeyi engellemez, birlikte kaldırılır.
            Veritabani.Calistir("DELETE FROM UyeAntrenorler WHERE UyeId=@id", new SQLiteParameter("@id", _uyeId));
            Veritabani.Calistir("DELETE FROM Uyeler WHERE UyeId=@id", new SQLiteParameter("@id", _uyeId));

            MessageBox.Show("Üye silindi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }

        private void Temizle()
        {
            _uyeId = -1;
            lblSecili.ForeColor = Color.LightGray;
            lblSecili.Text = "Üye seçilmedi";
            txtAd.Clear();
            txtTelefon.Clear();
            dtpDogum.Value = DateTime.Today.AddYears(-25);
            cmbCinsiyet.SelectedIndex = -1;
            cmbZamanlama.SelectedIndex = -1;
            lblBilgi.Text = "";
            grid.ClearSelection();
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

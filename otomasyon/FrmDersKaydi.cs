using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Ders kaydı: üyeyi seçilen dersin seçilen tarihine yazar. Kontenjan ve üyelik süresi kontrol edilir.
    public class FrmDersKaydi : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private static readonly Dictionary<string, DayOfWeek> GunHaritasi = new Dictionary<string, DayOfWeek>
        {
            { "Pazartesi", DayOfWeek.Monday },
            { "Salı", DayOfWeek.Tuesday },
            { "Çarşamba", DayOfWeek.Wednesday },
            { "Perşembe", DayOfWeek.Thursday },
            { "Cuma", DayOfWeek.Friday },
            { "Cumartesi", DayOfWeek.Saturday },
            { "Pazar", DayOfWeek.Sunday }
        };

        private class Ders
        {
            public int Id;
            public string Ad;
            public string Gun;
            public string Saat;
            public int Kontenjan;
            public string Antrenor;
            public override string ToString()
            {
                return Ad + " - " + Gun + " " + Saat + " (" + Antrenor + ")";
            }
        }

        private ComboBox cmbDers;
        private DateTimePicker dtpTarih;
        private TextBox txtUyeNo, txtAd;
        private Label lblKontenjan, lblUyelik, lblBilgi, lblSayi;
        private DataGridView grid;

        private int _uyeId = -1;
        private DateTime _uyeBitis = DateTime.MinValue;

        public FrmDersKaydi()
        {
            Text = "TORA GYM - Ders Kaydı";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            DersleriYukle();
            KayitlariYukle();
        }

        // ---------------- Sol panel: ders ve üye seçimi ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "DERS KAYDI",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Ders", 32, 54));
            cmbDers = new ComboBox
            {
                Bounds = new Rectangle(30, 76, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDers.SelectedIndexChanged += CmbDers_SelectedIndexChanged;
            p.Controls.Add(cmbDers);

            p.Controls.Add(MakeLabel("Tarih", 32, 118));
            dtpTarih = new DateTimePicker
            {
                Bounds = new Rectangle(30, 140, 180, 30),
                Font = new Font("Segoe UI", 12F),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };
            dtpTarih.ValueChanged += (s, e) => KayitlariYukle();
            p.Controls.Add(dtpTarih);

            lblKontenjan = new Label
            {
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(222, 132, 195, 44)
            };
            p.Controls.Add(lblKontenjan);

            p.Controls.Add(MakeLabel("Üye No / Ad", 32, 190));
            txtUyeNo = MakeTextBox(30, 212, 250);
            txtUyeNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UyeAra(); }
            };
            p.Controls.Add(txtUyeNo);

            var btnAra = new RoundedButton { Text = "Üye Ara", Bounds = new Rectangle(295, 210, 115, 34) };
            btnAra.BackColor = p.BackColor;
            btnAra.Click += (s, e) => UyeAra();
            p.Controls.Add(btnAra);

            p.Controls.Add(MakeLabel("Ad Soyad", 32, 254));
            txtAd = MakeTextBox(30, 276, 380);
            txtAd.ReadOnly = true;
            p.Controls.Add(txtAd);

            lblUyelik = new Label
            {
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 318, 400, 28)
            };
            p.Controls.Add(lblUyelik);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 352, 400, 70)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "Ders seçilince tarih, dersin bir sonraki gününe ayarlanır." + Environment.NewLine +
                       "Seçili ders ve tarihte kayıtlı üyeler sağda listelenir.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 440, 400, 50)
            });
        }

        // ---------------- Sağ panel: kayıtlı üyeler ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "KAYITLI ÜYELER",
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
            grid.Columns.Add("no", "Üye No");
            grid.Columns.Add("ad", "Ad Soyad");
            grid.Columns.Add("tel", "Telefon");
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
            alt.Controls.Add(MakeBtn("Rezervasyon Yap", (s, e) => RezervasyonYap()), 1, 0);
            alt.Controls.Add(MakeBtn("İptal Et", (s, e) => IptalEt()), 2, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 3, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 4, 0);
            Controls.Add(alt);
        }

        // ---------------- Veri ----------------
        private void DersleriYukle()
        {
            cmbDers.Items.Clear();
            DataTable t = Veritabani.Sorgula(
                @"SELECT d.DersId, d.Ad, d.Gun, d.Saat, d.Kontenjan, IFNULL(a.AdSoyad, '-') AS Antrenor
                  FROM Dersler d
                  LEFT JOIN Antrenorler a ON a.AntrenorId = d.AntrenorId
                  WHERE (@rol <> 'Antrenor' OR d.AntrenorId = @ant)
                  ORDER BY d.Ad, d.Gun, d.Saat",
                new SQLiteParameter("@rol", Oturum.Rol ?? ""),
                new SQLiteParameter("@ant", Oturum.AntrenorId));

            foreach (DataRow r in t.Rows)
            {
                cmbDers.Items.Add(new Ders
                {
                    Id = Convert.ToInt32(r["DersId"]),
                    Ad = r["Ad"].ToString(),
                    Gun = r["Gun"].ToString(),
                    Saat = r["Saat"].ToString(),
                    Kontenjan = Convert.ToInt32(r["Kontenjan"]),
                    Antrenor = r["Antrenor"].ToString()
                });
            }
            cmbDers.SelectedIndex = -1;

            if (t.Rows.Count == 0)
            {
                lblBilgi.Text = "Henüz ders yok. Önce 'Ders Programı' ekranından ders ekleyin.";
            }
        }

        private static DateTime SonrakiTarih(string gun)
        {
            DayOfWeek hedef = GunHaritasi.ContainsKey(gun) ? GunHaritasi[gun] : DayOfWeek.Monday;
            int fark = ((int)hedef - (int)DateTime.Today.DayOfWeek + 7) % 7;
            return DateTime.Today.AddDays(fark);
        }

        private string TarihMetni()
        {
            return dtpTarih.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private void CmbDers_SelectedIndexChanged(object sender, EventArgs e)
        {
            var d = cmbDers.SelectedItem as Ders;
            if (d != null)
            {
                dtpTarih.Value = SonrakiTarih(d.Gun);
            }
            lblBilgi.Text = "";
            KayitlariYukle();
        }

        private void KayitlariYukle()
        {
            if (grid == null || lblKontenjan == null || lblSayi == null) return;

            grid.Rows.Clear();
            var d = cmbDers.SelectedItem as Ders;
            if (d == null)
            {
                lblKontenjan.Text = "";
                lblSayi.Text = "";
                return;
            }

            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad, IFNULL(u.Telefon, '') AS Telefon
                  FROM Rezervasyonlar r
                  INNER JOIN Uyeler u ON u.UyeId = r.UyeId
                  WHERE r.DersId = @d AND r.Tarih = @t
                  ORDER BY u.AdSoyad",
                new SQLiteParameter("@d", d.Id),
                new SQLiteParameter("@t", TarihMetni()));

            foreach (DataRow r in t.Rows)
            {
                grid.Rows.Add(r["UyeId"].ToString(), r["AdSoyad"].ToString(), r["Telefon"].ToString());
            }
            grid.ClearSelection();

            int dolu = t.Rows.Count;
            lblKontenjan.Text = "Dolu: " + dolu + " / " + d.Kontenjan;
            lblKontenjan.ForeColor = dolu >= d.Kontenjan ? Color.IndianRed : GymTheme.Orange;
            lblSayi.Text = "Kalan yer: " + Math.Max(0, d.Kontenjan - dolu);
        }

        // ---------------- Üye arama ----------------
        private void UyeAra()
        {
            lblBilgi.Text = "";
            lblUyelik.Text = "";
            _uyeId = -1;
            _uyeBitis = DateTime.MinValue;
            txtAd.Clear();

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

            DataTable son = Veritabani.Sorgula(
                "SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));

            DateTime bitis;
            if (son.Rows[0][0] != DBNull.Value &&
                DateTime.TryParseExact(Convert.ToString(son.Rows[0][0]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
            {
                _uyeBitis = bitis;
                bool aktif = bitis >= DateTime.Today;
                lblUyelik.ForeColor = aktif ? Color.LightGreen : Color.IndianRed;
                lblUyelik.Text = (aktif ? "Üyelik bitişi: " : "Üyelik bitti: ") + bitis.ToString("dd.MM.yyyy");
            }
            else
            {
                lblUyelik.ForeColor = Color.IndianRed;
                lblUyelik.Text = "Henüz üyeliği yok.";
            }
        }

        // ---------------- Rezervasyon ----------------
        private void RezervasyonYap()
        {
            lblBilgi.Text = "";

            var d = cmbDers.SelectedItem as Ders;
            if (d == null)
            {
                lblBilgi.Text = "Önce bir ders seçin.";
                return;
            }
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }

            DateTime tarih = dtpTarih.Value.Date;
            if (tarih < DateTime.Today)
            {
                lblBilgi.Text = "Geçmiş bir tarihe rezervasyon yapılamaz.";
                return;
            }

            DayOfWeek dersGunu = GunHaritasi.ContainsKey(d.Gun) ? GunHaritasi[d.Gun] : DayOfWeek.Monday;
            if (tarih.DayOfWeek != dersGunu)
            {
                lblBilgi.Text = d.Ad + " dersi " + d.Gun + " günleri yapılıyor." + Environment.NewLine +
                                "Seçilen tarih " + tarih.ToString("dddd", TR) + " gününe denk geliyor.";
                return;
            }

            if (_uyeBitis < tarih)
            {
                lblBilgi.Text = "Üyeliği bu tarihte geçerli değil." + Environment.NewLine +
                                "Önce ödeme alınmalı.";
                return;
            }

            string tarihMetni = TarihMetni();

            DataTable ayni = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Rezervasyonlar WHERE DersId=@d AND UyeId=@u AND Tarih=@t",
                new SQLiteParameter("@d", d.Id),
                new SQLiteParameter("@u", _uyeId),
                new SQLiteParameter("@t", tarihMetni));
            if (Convert.ToInt32(ayni.Rows[0][0]) > 0)
            {
                lblBilgi.Text = txtAd.Text + " bu derse bu tarih için zaten kayıtlı.";
                return;
            }

            DataTable dolu = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Rezervasyonlar WHERE DersId=@d AND Tarih=@t",
                new SQLiteParameter("@d", d.Id),
                new SQLiteParameter("@t", tarihMetni));
            if (Convert.ToInt32(dolu.Rows[0][0]) >= d.Kontenjan)
            {
                lblBilgi.Text = "Kontenjan dolu (" + d.Kontenjan + " kişi). Kayıt yapılamaz.";
                return;
            }

            try
            {
                Veritabani.Calistir(
                    "INSERT INTO Rezervasyonlar (DersId, UyeId, Tarih) VALUES (@d, @u, @t)",
                    new SQLiteParameter("@d", d.Id),
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@t", tarihMetni));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyon kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ad = txtAd.Text;
            MessageBox.Show(
                ad + " için " + d.Ad + " dersine rezervasyon yapıldı." + Environment.NewLine +
                tarih.ToString("dd.MM.yyyy") + " " + d.Saat,
                "Rezervasyon Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);

            UyeyiTemizle();
            KayitlariYukle();
        }

        private void IptalEt()
        {
            lblBilgi.Text = "";
            var d = cmbDers.SelectedItem as Ders;
            if (d == null)
            {
                lblBilgi.Text = "Önce bir ders seçin.";
                return;
            }
            if (grid.SelectedRows.Count == 0)
            {
                lblBilgi.Text = "Önce sağdaki tablodan bir üye seçin.";
                return;
            }

            int uyeId = Convert.ToInt32(grid.SelectedRows[0].Cells["no"].Value);
            string uyeAd = grid.SelectedRows[0].Cells["ad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(
                uyeAd + " için bu rezervasyon iptal edilsin mi?", "İptal onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir(
                "DELETE FROM Rezervasyonlar WHERE DersId=@d AND UyeId=@u AND Tarih=@t",
                new SQLiteParameter("@d", d.Id),
                new SQLiteParameter("@u", uyeId),
                new SQLiteParameter("@t", TarihMetni()));

            KayitlariYukle();
        }

        private void UyeyiTemizle()
        {
            _uyeId = -1;
            _uyeBitis = DateTime.MinValue;
            txtUyeNo.Clear();
            txtAd.Clear();
            lblUyelik.Text = "";
            lblBilgi.Text = "";
            txtUyeNo.Focus();
        }

        private void Temizle()
        {
            UyeyiTemizle();
            cmbDers.SelectedIndex = -1;
            KayitlariYukle();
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

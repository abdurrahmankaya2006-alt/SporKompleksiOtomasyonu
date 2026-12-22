using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace otomasyon
{
    // Antrenör kayıt ve üye atama: antrenörleri yönetir, her üyeye bir antrenör atar.
    // Yönetici her antrenöre giriş hesabı (kullanıcı adı + şifre) de verebilir.
    public class FrmAntrenorler : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private TextBox txtAd, txtTelefon, txtUcret, txtUye;
        private ComboBox cmbUzmanlik;
        private DataGridView gridAntrenor, gridUye;
        private Label lblBilgi, lblUyeBaslik;
        private int _antrenorId = -1;

        public FrmAntrenorler()
        {
            Text = "TORA GYM - Antrenörler";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildLeftPanel();
            BuildRightPanel();
            BuildBottomBar();
            AntrenorleriListele();
            UyeleriListele();
        }

        // ---------------- Sol panel: antrenör formu ve üye atama ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ANTRENÖR BİLGİSİ",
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

            p.Controls.Add(MakeLabel("Seans ücreti (₺)", 232, 118));
            txtUcret = MakeTextBox(230, 140, 180);
            p.Controls.Add(txtUcret);

            p.Controls.Add(MakeLabel("Uzmanlık", 32, 182));
            cmbUzmanlik = new ComboBox
            {
                Bounds = new Rectangle(30, 204, 380, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUzmanlik.Items.AddRange(new object[]
            {
                "Fitness", "Kişisel antrenörlük", "Pilates", "Yoga", "Crossfit", "Yüzme", "Beslenme", "Genel"
            });
            p.Controls.Add(cmbUzmanlik);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 242, 400, 40)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(new Label
            {
                Text = "ÜYE ATAMA",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 294, p.Width, 30)
            });

            p.Controls.Add(MakeLabel("Seçili antrenöre atanacak üye (No / Ad)", 32, 330));
            txtUye = MakeTextBox(30, 354, 250);
            txtUye.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Ata(); }
            };
            p.Controls.Add(txtUye);

            var btnAta = new RoundedButton { Text = "Üye Ata", Bounds = new Rectangle(295, 352, 115, 34) };
            btnAta.BackColor = p.BackColor;
            btnAta.Click += (s, e) => Ata();
            p.Controls.Add(btnAta);

            p.Controls.Add(new Label
            {
                Text = "Atamayı kaldırmak için sağdaki alt tablodan bir üye seçin.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 400, 400, 26)
            });

            var btnKaldir = new RoundedButton { Text = "Atamayı Kaldır", Bounds = new Rectangle(30, 436, 380, 40) };
            btnKaldir.BackColor = p.BackColor;
            btnKaldir.Click += (s, e) => AtamayiKaldir();
            p.Controls.Add(btnKaldir);
        }

        // ---------------- Sağ panel: antrenör ve üye tabloları ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ANTRENÖRLER",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            gridAntrenor = MakeGrid(new Rectangle(15, 52, p.Width - 30, 205));
            gridAntrenor.Columns.Add("id", "Id");
            gridAntrenor.Columns.Add("ad", "Ad Soyad");
            gridAntrenor.Columns.Add("uzmanlik", "Uzmanlık");
            gridAntrenor.Columns.Add("telefon", "Telefon");
            gridAntrenor.Columns.Add("uye", "Üye");
            gridAntrenor.Columns.Add("hesap", "Hesap");
            gridAntrenor.Columns.Add("ucretham", "UcretHam");
            gridAntrenor.Columns["id"].Visible = false;
            gridAntrenor.Columns["ucretham"].Visible = false;
            gridAntrenor.Columns["uye"].FillWeight = 40;
            gridAntrenor.CellClick += GridAntrenor_CellClick;
            p.Controls.Add(gridAntrenor);

            lblUyeBaslik = new Label
            {
                Text = "SEÇİLİ ANTRENÖRÜN ÜYELERİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 262, p.Width, 26)
            };
            p.Controls.Add(lblUyeBaslik);

            gridUye = MakeGrid(new Rectangle(15, 292, p.Width - 30, 205));
            gridUye.Columns.Add("no", "Üye No");
            gridUye.Columns.Add("ad", "Ad Soyad");
            p.Controls.Add(gridUye);
        }

        // ---------------- Alt buton şeridi ----------------
        private void BuildBottomBar()
        {
            var alt = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = GymTheme.Black,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(10)
            };
            for (int i = 0; i < 6; i++) alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            alt.Controls.Add(MakeBtn("Ekle", (s, e) => Ekle()), 0, 0);
            alt.Controls.Add(MakeBtn("Güncelle", (s, e) => Guncelle()), 1, 0);
            alt.Controls.Add(MakeBtn("Sil", (s, e) => Sil()), 2, 0);
            alt.Controls.Add(MakeBtn("Temizle", (s, e) => Temizle()), 3, 0);
            alt.Controls.Add(MakeBtn("Giriş Hesabı", (s, e) => HesapAc()), 4, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 5, 0);
            Controls.Add(alt);
        }

        // ---------------- Listeleme ----------------
        private void AntrenorleriListele()
        {
            DataTable t = Veritabani.Sorgula(
                @"SELECT a.AntrenorId, a.AdSoyad, a.Uzmanlik, a.Telefon, a.Ucret,
                         (SELECT COUNT(*) FROM UyeAntrenorler ua WHERE ua.AntrenorId = a.AntrenorId) AS UyeSayisi,
                         (SELECT k.KullaniciAdi FROM Kullanicilar k
                          WHERE k.AntrenorId = a.AntrenorId AND k.Rol = 'Antrenor'
                          ORDER BY k.KullaniciId LIMIT 1) AS Hesap
                  FROM Antrenorler a
                  ORDER BY a.AdSoyad");

            gridAntrenor.Rows.Clear();
            foreach (DataRow r in t.Rows)
            {
                double ucret = r["Ucret"] == DBNull.Value ? 0 : Convert.ToDouble(r["Ucret"]);
                string hesap = r["Hesap"] == DBNull.Value ? "-" : r["Hesap"].ToString();
                gridAntrenor.Rows.Add(
                    r["AntrenorId"].ToString(),
                    r["AdSoyad"].ToString(),
                    Convert.ToString(r["Uzmanlik"]),
                    Convert.ToString(r["Telefon"]),
                    r["UyeSayisi"].ToString(),
                    hesap,
                    ucret.ToString(CultureInfo.InvariantCulture));
            }
            gridAntrenor.ClearSelection();

            if (_antrenorId != -1)
            {
                foreach (DataGridViewRow satir in gridAntrenor.Rows)
                {
                    if (Convert.ToInt32(satir.Cells["id"].Value) == _antrenorId)
                    {
                        satir.Selected = true;
                        break;
                    }
                }
            }
        }

        private void UyeleriListele()
        {
            gridUye.Rows.Clear();
            if (_antrenorId == -1)
            {
                lblUyeBaslik.Text = "SEÇİLİ ANTRENÖRÜN ÜYELERİ";
                return;
            }

            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad
                  FROM UyeAntrenorler ua
                  INNER JOIN Uyeler u ON u.UyeId = ua.UyeId
                  WHERE ua.AntrenorId = @a
                  ORDER BY u.AdSoyad",
                new SQLiteParameter("@a", _antrenorId));

            foreach (DataRow r in t.Rows)
            {
                gridUye.Rows.Add(r["UyeId"].ToString(), r["AdSoyad"].ToString());
            }
            gridUye.ClearSelection();
            lblUyeBaslik.Text = txtAd.Text.Trim().ToUpper(TR) + " - ÜYELERİ (" + t.Rows.Count + ")";
        }

        private void GridAntrenor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = gridAntrenor.Rows[e.RowIndex];

            _antrenorId = Convert.ToInt32(satir.Cells["id"].Value);
            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtTelefon.Text = Convert.ToString(satir.Cells["telefon"].Value);
            decimal ucret = decimal.Parse(satir.Cells["ucretham"].Value.ToString(), CultureInfo.InvariantCulture);
            txtUcret.Text = ucret == 0 ? "" : ucret.ToString("0.##", TR);
            cmbUzmanlik.SelectedIndex = cmbUzmanlik.FindStringExact(Convert.ToString(satir.Cells["uzmanlik"].Value));
            lblBilgi.Text = "";
            UyeleriListele();
        }

        // ---------------- Antrenör işlemleri ----------------
        private static string SadeceRakam(string metin)
        {
            var sb = new StringBuilder();
            foreach (char c in metin)
            {
                if (char.IsDigit(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        private bool Dogrula(out decimal ucret)
        {
            ucret = 0m;
            lblBilgi.Text = "";

            if (txtAd.Text.Trim() == "")
            {
                lblBilgi.Text = "Ad soyad boş olamaz.";
                return false;
            }
            if (cmbUzmanlik.SelectedIndex == -1)
            {
                lblBilgi.Text = "Uzmanlık seçin.";
                return false;
            }

            string tel = txtTelefon.Text.Trim();
            if (tel != "")
            {
                int hane = SadeceRakam(tel).Length;
                if (hane < 10 || hane > 11)
                {
                    lblBilgi.Text = "Telefon 10-11 haneli olmalı (boş bırakabilirsiniz).";
                    return false;
                }
            }

            string ucretMetin = txtUcret.Text.Replace("₺", "").Trim().Replace('.', ',');
            if (ucretMetin != "" &&
                (!decimal.TryParse(ucretMetin, NumberStyles.AllowDecimalPoint, TR, out ucret) || ucret < 0))
            {
                lblBilgi.Text = "Seans ücreti geçerli bir sayı olmalı (örnek: 350 ya da 350,50).";
                return false;
            }
            return true;
        }

        private void Ekle()
        {
            decimal ucret;
            if (!Dogrula(out ucret)) return;

            Veritabani.Calistir(
                "INSERT INTO Antrenorler (AdSoyad, Telefon, Uzmanlik, Ucret) VALUES (@a, @t, @u, @c)",
                new SQLiteParameter("@a", txtAd.Text.Trim()),
                new SQLiteParameter("@t", txtTelefon.Text.Trim()),
                new SQLiteParameter("@u", cmbUzmanlik.Text),
                new SQLiteParameter("@c", (double)ucret));

            MessageBox.Show("Antrenör eklendi. Giriş hesabı vermek için tablodan seçip 'Giriş Hesabı' düğmesine basın.",
                "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            AntrenorleriListele();
        }

        private void Guncelle()
        {
            if (_antrenorId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir antrenör seçin.";
                return;
            }

            decimal ucret;
            if (!Dogrula(out ucret)) return;

            Veritabani.Calistir(
                "UPDATE Antrenorler SET AdSoyad=@a, Telefon=@t, Uzmanlik=@u, Ucret=@c WHERE AntrenorId=@id",
                new SQLiteParameter("@a", txtAd.Text.Trim()),
                new SQLiteParameter("@t", txtTelefon.Text.Trim()),
                new SQLiteParameter("@u", cmbUzmanlik.Text),
                new SQLiteParameter("@c", (double)ucret),
                new SQLiteParameter("@id", _antrenorId));

            MessageBox.Show("Antrenör güncellendi.", "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AntrenorleriListele();
            UyeleriListele();
        }

        private void Sil()
        {
            if (_antrenorId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir antrenör seçin.";
                return;
            }

            int uyeSayisi = Sayi("SELECT COUNT(*) FROM UyeAntrenorler WHERE AntrenorId=@id");
            if (uyeSayisi > 0)
            {
                MessageBox.Show(
                    "Bu antrenöre atanmış " + uyeSayisi + " üye var." + Environment.NewLine +
                    "Önce üyelerin atamasını kaldırın ya da başka antrenöre aktarın.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kayit = Sayi("SELECT COUNT(*) FROM Dersler WHERE AntrenorId=@id") +
                        Sayi("SELECT COUNT(*) FROM AntrenmanProgramlari WHERE AntrenorId=@id");
            if (kayit > 0)
            {
                MessageBox.Show(
                    "Bu antrenörün ders ya da antrenman programı kayıtları var, silinemez.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili antrenör (ve varsa giriş hesabı) silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM Kullanicilar WHERE AntrenorId=@id AND Rol='Antrenor'",
                new SQLiteParameter("@id", _antrenorId));
            Veritabani.Calistir("DELETE FROM Antrenorler WHERE AntrenorId=@id",
                new SQLiteParameter("@id", _antrenorId));

            Temizle();
            AntrenorleriListele();
        }

        // Seçili antrenör için tek değer döndüren COUNT sorgusu
        private int Sayi(string sql)
        {
            return Convert.ToInt32(Veritabani.Sorgula(sql,
                new SQLiteParameter("@id", _antrenorId)).Rows[0][0]);
        }

        private void Temizle()
        {
            _antrenorId = -1;
            txtAd.Clear();
            txtTelefon.Clear();
            txtUcret.Clear();
            txtUye.Clear();
            cmbUzmanlik.SelectedIndex = -1;
            lblBilgi.Text = "";
            gridAntrenor.ClearSelection();
            UyeleriListele();
            txtAd.Focus();
        }

        // ---------------- Giriş hesabı ----------------
        private void HesapAc()
        {
            lblBilgi.Text = "";
            if (_antrenorId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir antrenör seçin.";
                return;
            }

            using (var f = new HesapFormu(_antrenorId, txtAd.Text.Trim()))
            {
                f.ShowDialog(this);
            }
            AntrenorleriListele();
        }

        // Seçili antrenör için kullanıcı adı / şifre oluşturma, değiştirme ve silme penceresi
        private class HesapFormu : Form
        {
            private readonly int _antrenorId;
            private int _kullaniciId = -1;
            private TextBox txtKadi, txtSifre;
            private CheckBox chkGoster;
            private Label lblDurum, lblHata;

            public HesapFormu(int antrenorId, string ad)
            {
                _antrenorId = antrenorId;

                Text = "TORA GYM - Giriş Hesabı";
                ClientSize = new Size(460, 410);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = Color.FromArgb(18, 18, 18);

                Controls.Add(new Label
                {
                    Text = "GİRİŞ HESABI",
                    ForeColor = GymTheme.Orange,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = new Rectangle(0, 12, ClientSize.Width, 36)
                });

                Controls.Add(new Label
                {
                    Text = "Antrenör: " + ad,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = new Rectangle(20, 54, ClientSize.Width - 40, 28)
                });

                lblDurum = new Label
                {
                    ForeColor = Color.LightGray,
                    Font = new Font("Segoe UI", 9.5F),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = new Rectangle(20, 84, ClientSize.Width - 40, 44)
                };
                Controls.Add(lblDurum);

                Controls.Add(MakeLabel("Kullanıcı adı", 32, 138));
                txtKadi = MakeTextBox(30, 160, 400);
                Controls.Add(txtKadi);

                Controls.Add(MakeLabel("Şifre", 32, 204));
                txtSifre = MakeTextBox(30, 226, 400);
                txtSifre.UseSystemPasswordChar = true;
                Controls.Add(txtSifre);

                chkGoster = new CheckBox
                {
                    Text = "Şifreyi göster",
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 9F),
                    AutoSize = true,
                    Cursor = Cursors.Hand,
                    Location = new Point(32, 264)
                };
                chkGoster.CheckedChanged += (s, e) => txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
                Controls.Add(chkGoster);

                lblHata = new Label
                {
                    ForeColor = Color.IndianRed,
                    Font = new Font("Segoe UI", 9.5F),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = new Rectangle(20, 292, ClientSize.Width - 40, 44)
                };
                Controls.Add(lblHata);

                var btnKaydet = new RoundedButton { Text = "Kaydet", Bounds = new Rectangle(30, 348, 130, 44) };
                btnKaydet.BackColor = BackColor;
                btnKaydet.Click += (s, e) => Kaydet();
                Controls.Add(btnKaydet);

                var btnSil = new RoundedButton { Text = "Hesabı Sil", Bounds = new Rectangle(165, 348, 130, 44) };
                btnSil.BackColor = BackColor;
                btnSil.Click += (s, e) => HesabiSil();
                Controls.Add(btnSil);

                var btnKapat = new RoundedButton { Text = "Kapat", Bounds = new Rectangle(300, 348, 130, 44) };
                btnKapat.BackColor = BackColor;
                btnKapat.Click += (s, e) => Close();
                Controls.Add(btnKapat);

                MevcutHesabiYukle();
            }

            private void MevcutHesabiYukle()
            {
                DataTable t = Veritabani.Sorgula(
                    @"SELECT KullaniciId, KullaniciAdi FROM Kullanicilar
                      WHERE AntrenorId = @a AND Rol = 'Antrenor'
                      ORDER BY KullaniciId LIMIT 1",
                    new SQLiteParameter("@a", _antrenorId));

                if (t.Rows.Count > 0)
                {
                    _kullaniciId = Convert.ToInt32(t.Rows[0]["KullaniciId"]);
                    txtKadi.Text = t.Rows[0]["KullaniciAdi"].ToString();
                    lblDurum.ForeColor = Color.LightGreen;
                    lblDurum.Text = "Bu antrenörün giriş hesabı var." + Environment.NewLine +
                                    "Şifreyi boş bırakırsanız şifre değişmez.";
                }
                else
                {
                    lblDurum.ForeColor = Color.LightGray;
                    lblDurum.Text = "Bu antrenörün henüz giriş hesabı yok." + Environment.NewLine +
                                    "Kullanıcı adı ve şifre belirleyip Kaydet'e basın.";
                }
            }

            private void Kaydet()
            {
                lblHata.Text = "";
                string kadi = txtKadi.Text.Trim();
                string sifre = txtSifre.Text;

                if (!System.Text.RegularExpressions.Regex.IsMatch(kadi, "^[A-Za-z0-9._]{3,20}$"))
                {
                    lblHata.Text = "Kullanıcı adı 3-20 karakter olmalı (harf, rakam, nokta ya da alt çizgi).";
                    return;
                }
                if (_kullaniciId == -1 && sifre.Length < 4)
                {
                    lblHata.Text = "Şifre en az 4 karakter olmalı.";
                    return;
                }
                if (sifre != "" && sifre.Length < 4)
                {
                    lblHata.Text = "Şifre en az 4 karakter olmalı.";
                    return;
                }

                DataTable ayni = Veritabani.Sorgula(
                    "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@k AND KullaniciId<>@id",
                    new SQLiteParameter("@k", kadi),
                    new SQLiteParameter("@id", _kullaniciId));
                if (Convert.ToInt32(ayni.Rows[0][0]) > 0)
                {
                    lblHata.Text = "Bu kullanıcı adı başka bir hesapta kullanılıyor.";
                    return;
                }

                try
                {
                    if (_kullaniciId == -1)
                    {
                        Veritabani.Calistir(
                            "INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, Rol, AntrenorId) VALUES (@k, @s, 'Antrenor', @a)",
                            new SQLiteParameter("@k", kadi),
                            new SQLiteParameter("@s", Veritabani.Hashle(sifre)),
                            new SQLiteParameter("@a", _antrenorId));
                    }
                    else if (sifre == "")
                    {
                        Veritabani.Calistir(
                            "UPDATE Kullanicilar SET KullaniciAdi=@k WHERE KullaniciId=@id",
                            new SQLiteParameter("@k", kadi),
                            new SQLiteParameter("@id", _kullaniciId));
                    }
                    else
                    {
                        Veritabani.Calistir(
                            "UPDATE Kullanicilar SET KullaniciAdi=@k, SifreHash=@s WHERE KullaniciId=@id",
                            new SQLiteParameter("@k", kadi),
                            new SQLiteParameter("@s", Veritabani.Hashle(sifre)),
                            new SQLiteParameter("@id", _kullaniciId));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hesap kaydedilemedi: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Giriş hesabı kaydedildi." + Environment.NewLine +
                                "Kullanıcı adı: " + kadi, "TORA GYM",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }

            private void HesabiSil()
            {
                lblHata.Text = "";
                if (_kullaniciId == -1)
                {
                    lblHata.Text = "Silinecek bir hesap yok.";
                    return;
                }

                DialogResult cevap = MessageBox.Show("Bu antrenörün giriş hesabı silinsin mi?", "Hesabı sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap != DialogResult.Yes) return;

                Veritabani.Calistir("DELETE FROM Kullanicilar WHERE KullaniciId=@id",
                    new SQLiteParameter("@id", _kullaniciId));
                DialogResult = DialogResult.OK;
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

        // ---------------- Üye atama ----------------
        private void Ata()
        {
            lblBilgi.Text = "";
            if (_antrenorId == -1)
            {
                lblBilgi.Text = "Önce tablodan bir antrenör seçin.";
                return;
            }

            string giris = txtUye.Text.Trim();
            if (giris == "")
            {
                lblBilgi.Text = "Atanacak üyenin numarasını ya da adını girin.";
                return;
            }

            DataTable bulunan;
            int no;
            if (int.TryParse(giris, out no))
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE UyeId=@id",
                    new SQLiteParameter("@id", no));
            }
            else
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad FROM Uyeler WHERE AdSoyad LIKE @ad ORDER BY AdSoyad",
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

            int uyeId = Convert.ToInt32(bulunan.Rows[0]["UyeId"]);
            string uyeAd = bulunan.Rows[0]["AdSoyad"].ToString();

            DataTable mevcut = Veritabani.Sorgula(
                @"SELECT a.AntrenorId, a.AdSoyad
                  FROM UyeAntrenorler ua
                  INNER JOIN Antrenorler a ON a.AntrenorId = ua.AntrenorId
                  WHERE ua.UyeId = @u",
                new SQLiteParameter("@u", uyeId));

            if (mevcut.Rows.Count > 0)
            {
                int mevcutId = Convert.ToInt32(mevcut.Rows[0]["AntrenorId"]);
                if (mevcutId == _antrenorId)
                {
                    lblBilgi.Text = uyeAd + " zaten bu antrenörün üyesi.";
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    uyeAd + " şu anda " + mevcut.Rows[0]["AdSoyad"] + " adlı antrenörde." + Environment.NewLine +
                    "Seçili antrenöre aktarılsın mı?",
                    "Antrenör değişikliği", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes) return;
            }

            Veritabani.Calistir(
                "INSERT OR REPLACE INTO UyeAntrenorler (UyeId, AntrenorId) VALUES (@u, @a)",
                new SQLiteParameter("@u", uyeId),
                new SQLiteParameter("@a", _antrenorId));

            txtUye.Clear();
            MessageBox.Show(uyeAd + " antrenöre atandı.", "TORA GYM",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AntrenorleriListele();
            UyeleriListele();
        }

        private void AtamayiKaldir()
        {
            lblBilgi.Text = "";
            if (gridUye.SelectedRows.Count == 0)
            {
                lblBilgi.Text = "Önce sağ alttaki tablodan bir üye seçin.";
                return;
            }

            int uyeId = Convert.ToInt32(gridUye.SelectedRows[0].Cells["no"].Value);
            string uyeAd = gridUye.SelectedRows[0].Cells["ad"].Value.ToString();

            DialogResult cevap = MessageBox.Show(
                uyeAd + " için antrenör ataması kaldırılsın mı?", "Atamayı kaldır",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM UyeAntrenorler WHERE UyeId=@u",
                new SQLiteParameter("@u", uyeId));

            AntrenorleriListele();
            UyeleriListele();
        }

        // ---------------- Yardımcılar ----------------
        private DataGridView MakeGrid(Rectangle sinir)
        {
            var g = new DataGridView
            {
                Bounds = sinir,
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
            g.ColumnHeadersDefaultCellStyle.BackColor = GymTheme.Black;
            g.ColumnHeadersDefaultCellStyle.ForeColor = GymTheme.Orange;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = GymTheme.Black;
            g.DefaultCellStyle.BackColor = GymTheme.Dark;
            g.DefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            return g;
        }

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

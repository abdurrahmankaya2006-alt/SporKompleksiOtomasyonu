using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace otomasyon
{
    // Yoklama (giriş / çıkış kaydı).
    // 1) Kart okut: kart numarası yazılıp Enter'a basılınca üye bulunur; dışarıdaysa giriş, içerideyse çıkış otomatik kaydedilir.
    //    (Gerçek kart okuyucu, numarayı klavyeden yazılmış gibi bu kutuya gönderir.)
    // 2) Elle: üye numarası ya da adıyla aranır, düğmeyle giriş / çıkış kaydedilir.
    // Üye aynı gün istediği kadar girip çıkabilir. Girişte üyelik geçerli olmalıdır.
    public class FrmYoklama : Form
    {
        private const string ZamanBicimi = "yyyy-MM-dd HH:mm:ss";

        private TextBox txtKart, txtUyeNo, txtAd, txtKartAta;
        private Panel pnlDurum;
        private Label lblDurum, lblDetay, lblBilgi, lblSayi;
        private RoundedButton btnIslem;
        private DataGridView grid;
        private int _uyeId = -1;
        private bool _aktif;
        private bool _iceride;
        private Color _durumRenk = Color.Gray;

        public FrmYoklama()
        {
            Text = "TORA GYM - Yoklama";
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
            BugunkuHareketleriYukle();

            Shown += (s, e) => txtKart.Focus(); // kart okuyucu için imleç hazır beklesin
        }

        // ---------------- Sol panel: kart okut, üye arama, durum, kart atama ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "YOKLAMA (GİRİŞ / ÇIKIŞ)",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            p.Controls.Add(MakeLabel("Kart okut (kart numarasını yazıp Enter'a basın)", 54));
            txtKart = MakeTextBox(30, 78, 380);
            txtKart.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; KartOkut(); }
            };
            p.Controls.Add(txtKart);

            p.Controls.Add(MakeLabel("Üye No / Ad (elle arama)", 120));
            txtUyeNo = MakeTextBox(30, 144, 250);
            txtUyeNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UyeAra(); }
            };
            p.Controls.Add(txtUyeNo);

            var btnAra = new RoundedButton { Text = "Üye Ara", Bounds = new Rectangle(295, 142, 115, 34) };
            btnAra.BackColor = p.BackColor;
            btnAra.Click += (s, e) => UyeAra();
            p.Controls.Add(btnAra);

            p.Controls.Add(MakeLabel("Ad Soyad", 184));
            txtAd = MakeTextBox(30, 208, 380);
            txtAd.ReadOnly = true;
            p.Controls.Add(txtAd);

            // Üyelik durumu / sonuç kutusu
            pnlDurum = new Panel { Bounds = new Rectangle(30, 250, 380, 160), BackColor = Color.FromArgb(30, 30, 30) };
            pnlDurum.Paint += (s, e) =>
                e.Graphics.DrawRectangle(new Pen(_durumRenk, 3), 1, 1, pnlDurum.Width - 3, pnlDurum.Height - 3);
            p.Controls.Add(pnlDurum);

            lblDurum = new Label
            {
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(0, 8, pnlDurum.Width, 44)
            };
            pnlDurum.Controls.Add(lblDurum);

            lblDetay = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(10, 54, pnlDurum.Width - 20, 100)
            };
            pnlDurum.Controls.Add(lblDetay);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 414, 400, 26)
            };
            p.Controls.Add(lblBilgi);

            p.Controls.Add(MakeLabel("Bu üyenin kart numarası", 444));
            txtKartAta = MakeTextBox(30, 468, 250);
            txtKartAta.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; KartAta(); }
            };
            p.Controls.Add(txtKartAta);

            var btnKartAta = new RoundedButton { Text = "Kartı Ata", Bounds = new Rectangle(295, 466, 115, 34) };
            btnKartAta.BackColor = p.BackColor;
            btnKartAta.Click += (s, e) => KartAta();
            p.Controls.Add(btnKartAta);
        }

        // ---------------- Sağ panel: bugünkü hareketler ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "BUGÜNKÜ GİRİŞ / ÇIKIŞLAR",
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
            grid.Columns.Add("uye", "Üye");
            grid.Columns.Add("giris", "Giriş");
            grid.Columns.Add("cikis", "Çıkış");
            grid.Columns.Add("sure", "Süre");
            grid.Columns["uye"].FillWeight = 150;
            grid.Columns["giris"].FillWeight = 60;
            grid.Columns["cikis"].FillWeight = 70;
            grid.Columns["sure"].FillWeight = 85;
            p.Controls.Add(grid);

            lblSayi = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(15, 468, p.Width - 30, 36)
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

            btnIslem = new RoundedButton { Text = "Giriş Kaydet", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnIslem.Click += (s, e) => IslemYap();
            var btnTemizle = new RoundedButton { Text = "Temizle", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnTemizle.Click += (s, e) => Temizle();
            var btnKapat = new RoundedButton { Text = "Kapat", Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            btnKapat.Click += (s, e) => Close();

            alt.Controls.Add(btnIslem, 1, 0);
            alt.Controls.Add(btnTemizle, 2, 0);
            alt.Controls.Add(btnKapat, 3, 0);
            Controls.Add(alt);
        }

        // ---------------- Kart okutma ----------------
        private void KartOkut()
        {
            string kart = txtKart.Text.Trim().ToUpperInvariant();
            txtKart.Clear(); // sıradaki kart için hazır
            lblBilgi.Text = "";
            if (kart == "") return;

            DataTable t = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad FROM Uyeler WHERE KartNo=@k",
                new SQLiteParameter("@k", kart));

            if (t.Rows.Count == 0)
            {
                _uyeId = -1;
                _aktif = false;
                _iceride = false;
                btnIslem.Text = "Giriş Kaydet";
                txtUyeNo.Clear();
                txtAd.Clear();
                txtKartAta.Clear();
                Durum("KART TANIMSIZ", Color.IndianRed,
                    "Bu kart numarası hiçbir üyeye atanmamış." + Environment.NewLine + "Kart: " + kart);
                return;
            }

            _uyeId = Convert.ToInt32(t.Rows[0]["UyeId"]);
            string ad = t.Rows[0]["AdSoyad"].ToString();
            txtAd.Text = ad;
            txtUyeNo.Text = _uyeId.ToString();
            txtKartAta.Text = kart;

            DateTime bitis;
            int kalan;
            int durum = UyelikDurumu(_uyeId, out bitis, out kalan);
            _aktif = durum == 1;

            DataTable acik = AcikKayit(_uyeId);
            _iceride = acik.Rows.Count > 0;

            if (_iceride)
            {
                // İçerideyse kart okutmak çıkış demektir (üyelik bitmiş olsa bile çıkış yapılabilir)
                DateTime giris;
                if (!CikisYaz(acik, out giris)) return;

                _iceride = false;
                btnIslem.Text = "Giriş Kaydet";
                string sure = giris == DateTime.MinValue
                    ? ""
                    : Environment.NewLine + "Salonda kalma süresi: " + SureMetni(DateTime.Now - giris);
                Durum("ÇIKIŞ KAYDEDİLDİ", GymTheme.Orange,
                    ad + sure + Environment.NewLine + "İyi günler!");
            }
            else if (_aktif)
            {
                if (!GirisYaz()) return;

                _iceride = true;
                btnIslem.Text = "Çıkış Kaydet";
                Durum("GİRİŞ ONAYLANDI", Color.LightGreen,
                    ad + Environment.NewLine +
                    "Üyelik bitişi: " + bitis.ToString("dd.MM.yyyy") + "  (kalan " + kalan + " gün)" +
                    Environment.NewLine + "Giriş saati: " + DateTime.Now.ToString("HH:mm"));
            }
            else
            {
                string neden = durum == 0
                    ? "Üyeliği yok, önce ödeme alınmalı."
                    : "Üyeliği " + bitis.ToString("dd.MM.yyyy") + " tarihinde bitmiş." +
                      Environment.NewLine + "Önce ödeme alınmalı.";
                Durum("GİRİŞ REDDEDİLDİ", Color.IndianRed, ad + Environment.NewLine + neden);
            }

            BugunkuHareketleriYukle();
            txtKart.Focus();
        }

        // ---------------- Kart atama ----------------
        private void KartAta()
        {
            lblBilgi.Text = "";
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }

            string kart = txtKartAta.Text.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(kart, "^[A-Z0-9]{3,20}$"))
            {
                lblBilgi.Text = "Kart numarası 3-20 karakter olmalı (harf ve rakam).";
                return;
            }

            DataTable baska = Veritabani.Sorgula(
                "SELECT AdSoyad FROM Uyeler WHERE KartNo=@k AND UyeId<>@id",
                new SQLiteParameter("@k", kart),
                new SQLiteParameter("@id", _uyeId));
            if (baska.Rows.Count > 0)
            {
                lblBilgi.Text = "Bu kart " + baska.Rows[0][0] + " adlı üyeye atanmış.";
                return;
            }

            try
            {
                Veritabani.Calistir("UPDATE Uyeler SET KartNo=@k WHERE UyeId=@id",
                    new SQLiteParameter("@k", kart),
                    new SQLiteParameter("@id", _uyeId));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kart atanamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtKartAta.Text = kart;
            MessageBox.Show(txtAd.Text + " için kart numarası kaydedildi: " + kart, "Kart Atandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void KartiGoster()
        {
            DataTable t = Veritabani.Sorgula("SELECT KartNo FROM Uyeler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            txtKartAta.Text = (t.Rows.Count == 0 || t.Rows[0][0] == DBNull.Value)
                ? ""
                : Convert.ToString(t.Rows[0][0]);
        }

        // ---------------- Elle üye arama ----------------
        private void UyeAra()
        {
            lblBilgi.Text = "";
            _uyeId = -1;
            _aktif = false;
            _iceride = false;
            btnIslem.Text = "Giriş Kaydet";
            txtAd.Clear();
            txtKartAta.Clear();
            Durum("Üye bulunamadı", Color.Gray, "");

            string giris = txtUyeNo.Text.Trim();
            if (giris == "")
            {
                Durum("Üye aranmadı", Color.Gray, "Üye numarası veya adı yazıp 'Üye Ara'ya basın.");
                lblBilgi.Text = "Üye numarası veya ad girin.";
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
                Durum("Birden fazla üye", Color.Gray, "Adı tamamlayın ya da üye numarası girin.");
                lblBilgi.Text = bulunan.Rows.Count + " üye bulundu.";
                return;
            }

            _uyeId = Convert.ToInt32(bulunan.Rows[0]["UyeId"]);
            txtAd.Text = bulunan.Rows[0]["AdSoyad"].ToString();
            txtUyeNo.Text = _uyeId.ToString();
            DurumGoster();
        }

        // 0 = üyelik yok, 1 = aktif, 2 = süresi bitmiş
        private int UyelikDurumu(int uyeId, out DateTime bitis, out int kalan)
        {
            bitis = DateTime.MinValue;
            kalan = 0;

            DataTable son = Veritabani.Sorgula(
                "SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id",
                new SQLiteParameter("@id", uyeId));

            if (son.Rows[0][0] == DBNull.Value ||
                !DateTime.TryParseExact(Convert.ToString(son.Rows[0][0]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out bitis))
            {
                bitis = DateTime.MinValue;
                return 0;
            }

            kalan = (bitis - DateTime.Today).Days;
            return kalan >= 0 ? 1 : 2;
        }

        // Üyenin bugün içeride (çıkış yapmamış) açık bir giriş kaydı var mı?
        private DataTable AcikKayit(int uyeId)
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return Veritabani.Sorgula(
                "SELECT YoklamaId, GirisZamani FROM Yoklamalar " +
                "WHERE UyeId=@id AND CikisZamani IS NULL AND substr(GirisZamani, 1, 10) = @b " +
                "ORDER BY YoklamaId DESC LIMIT 1",
                new SQLiteParameter("@id", uyeId),
                new SQLiteParameter("@b", bugun));
        }

        private void DurumGoster()
        {
            string ay = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            // Aynı gün birden çok giriş tek gün sayılır
            string ayGun = Convert.ToString(Veritabani.Sorgula(
                "SELECT COUNT(DISTINCT substr(GirisZamani, 1, 10)) FROM Yoklamalar " +
                "WHERE UyeId=@id AND substr(GirisZamani, 1, 7) = @ay",
                new SQLiteParameter("@id", _uyeId),
                new SQLiteParameter("@ay", ay)).Rows[0][0]);

            string sonGirisMetin = "-";
            DataTable sonGiris = Veritabani.Sorgula(
                "SELECT MAX(GirisZamani) FROM Yoklamalar WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            if (sonGiris.Rows[0][0] != DBNull.Value)
            {
                DateTime sg;
                if (DateTime.TryParseExact(Convert.ToString(sonGiris.Rows[0][0]), ZamanBicimi,
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out sg))
                {
                    sonGirisMetin = sg.ToString("dd.MM.yyyy HH:mm");
                }
            }

            // İçeride mi, dışarıda mı?
            DataTable acik = AcikKayit(_uyeId);
            _iceride = acik.Rows.Count > 0;
            string konum = "Şu an: Dışarıda";
            if (_iceride)
            {
                string g = Convert.ToString(acik.Rows[0]["GirisZamani"]);
                konum = "Şu an: SALONDA (giriş " + (g.Length >= 16 ? g.Substring(11, 5) : g) + ")";
            }
            btnIslem.Text = _iceride ? "Çıkış Kaydet" : "Giriş Kaydet";

            string ortak = "Bu ay: " + ayGun + " gün geldi" + Environment.NewLine +
                           "Son giriş: " + sonGirisMetin + Environment.NewLine + konum;

            DateTime bitis;
            int kalan;
            int durum = UyelikDurumu(_uyeId, out bitis, out kalan);
            _aktif = durum == 1;

            if (durum == 0)
            {
                Durum("ÜYELİĞİ YOK", Color.IndianRed,
                    "Henüz ödeme alınmamış." + Environment.NewLine + ortak);
            }
            else if (durum == 1)
            {
                Durum("ÜYELİK AKTİF", Color.LightGreen,
                    "Bitiş: " + bitis.ToString("dd.MM.yyyy") + "  (kalan " + kalan + " gün)" +
                    Environment.NewLine + ortak);
            }
            else
            {
                Durum("ÜYELİK BİTMİŞ", Color.IndianRed,
                    "Bitiş: " + bitis.ToString("dd.MM.yyyy") + "  (" + (-kalan) + " gün önce)" +
                    Environment.NewLine + ortak);
            }

            KartiGoster();
        }

        private void Durum(string baslik, Color renk, string detay)
        {
            lblDurum.Text = baslik;
            lblDurum.ForeColor = renk;
            lblDetay.Text = detay;
            _durumRenk = renk;
            pnlDurum.Invalidate();
        }

        private static string SureMetni(TimeSpan sure)
        {
            int dk = (int)Math.Round(sure.TotalMinutes);
            if (dk < 1) return "1 dk'dan az";
            if (dk < 60) return dk + " dk";
            return (dk / 60) + " sa " + (dk % 60) + " dk";
        }

        // ---------------- Kayıt yazma ----------------
        private bool GirisYaz()
        {
            try
            {
                string simdi = DateTime.Now.ToString(ZamanBicimi, CultureInfo.InvariantCulture);
                Veritabani.Calistir(
                    "INSERT INTO Yoklamalar (UyeId, GirisZamani) VALUES (@u, @z)",
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@z", simdi));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool CikisYaz(DataTable acik, out DateTime giris)
        {
            giris = DateTime.MinValue;
            try
            {
                int id = Convert.ToInt32(acik.Rows[0]["YoklamaId"]);
                DateTime.TryParseExact(Convert.ToString(acik.Rows[0]["GirisZamani"]), ZamanBicimi,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out giris);

                string simdi = DateTime.Now.ToString(ZamanBicimi, CultureInfo.InvariantCulture);
                Veritabani.Calistir(
                    "UPDATE Yoklamalar SET CikisZamani=@z WHERE YoklamaId=@id",
                    new SQLiteParameter("@z", simdi),
                    new SQLiteParameter("@id", id));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Çıkış kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Düğme: içerideyse çıkış, dışarıdaysa giriş kaydeder
        private void IslemYap()
        {
            lblBilgi.Text = "";
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }

            if (_iceride) CikisKaydet();
            else GirisKaydet();
        }

        private void GirisKaydet()
        {
            if (!_aktif)
            {
                MessageBox.Show(
                    "Bu üyenin üyeliği bitmiş ya da hiç yok." + Environment.NewLine +
                    "Giriş kaydedilemez, önce ödeme alınmalı.",
                    "Üyelik Geçersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!GirisYaz()) return;

            MessageBox.Show(txtAd.Text + " için giriş kaydedildi. İyi antrenmanlar!", "Giriş Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            BugunkuHareketleriYukle();
        }

        private void CikisKaydet()
        {
            DataTable acik = AcikKayit(_uyeId);
            if (acik.Rows.Count == 0)
            {
                lblBilgi.Text = "Açık giriş kaydı bulunamadı.";
                DurumGoster();
                return;
            }

            DateTime giris;
            if (!CikisYaz(acik, out giris)) return;

            string sure = giris == DateTime.MinValue
                ? ""
                : Environment.NewLine + "Salonda kalma süresi: " + SureMetni(DateTime.Now - giris);
            MessageBox.Show(txtAd.Text + " için çıkış kaydedildi." + sure + Environment.NewLine + "İyi günler!",
                "Çıkış Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Temizle();
            BugunkuHareketleriYukle();
        }

        private void BugunkuHareketleriYukle()
        {
            string bugun = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            DataTable t = Veritabani.Sorgula(
                @"SELECT u.UyeId, u.AdSoyad AS Uye, y.GirisZamani, y.CikisZamani
                  FROM Yoklamalar y
                  INNER JOIN Uyeler u ON u.UyeId = y.UyeId
                  WHERE substr(y.GirisZamani, 1, 10) = @b
                  ORDER BY y.YoklamaId DESC",
                new SQLiteParameter("@b", bugun));

            grid.Rows.Clear();
            int salonda = 0;
            var farkliUyeler = new HashSet<int>();

            foreach (DataRow r in t.Rows)
            {
                farkliUyeler.Add(Convert.ToInt32(r["UyeId"]));

                DateTime g;
                bool girisOk = DateTime.TryParseExact(Convert.ToString(r["GirisZamani"]), ZamanBicimi,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out g);
                string girisMetin = girisOk ? g.ToString("HH:mm") : "-";

                string cikisMetin;
                string sureMetin = "-";
                bool iceride = r["CikisZamani"] == DBNull.Value;
                if (iceride)
                {
                    cikisMetin = "İçeride";
                    salonda++;
                }
                else
                {
                    DateTime c;
                    if (DateTime.TryParseExact(Convert.ToString(r["CikisZamani"]), ZamanBicimi,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out c))
                    {
                        cikisMetin = c.ToString("HH:mm");
                        if (girisOk) sureMetin = SureMetni(c - g);
                    }
                    else
                    {
                        cikisMetin = "-";
                    }
                }

                int satir = grid.Rows.Add(r["Uye"].ToString(), girisMetin, cikisMetin, sureMetin);
                if (iceride) grid.Rows[satir].Cells["cikis"].Style.ForeColor = Color.LightGreen;
            }
            grid.ClearSelection();
            lblSayi.Text = "Şu an salonda: " + salonda + "   |   Bugün giren üye: " + farkliUyeler.Count;
        }

        private void Temizle()
        {
            txtKart.Clear();
            txtUyeNo.Clear();
            txtAd.Clear();
            txtKartAta.Clear();
            _uyeId = -1;
            _aktif = false;
            _iceride = false;
            btnIslem.Text = "Giriş Kaydet";
            lblBilgi.Text = "";
            Durum("Üye aranmadı", Color.LightGray,
                "Kartı okutun ya da üye numarası / adı yazıp 'Üye Ara'ya basın.");
            txtKart.Focus();
        }

        // ---------------- Yardımcılar ----------------
        private Label MakeLabel(string text, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Bounds = new Rectangle(32, y, 390, 22)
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

using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Üye profili: bir üyeyle ilgili her şey tek ekranda (üyelik, ödeme, giriş, ölçüm, program, ders).
    public class FrmUyeProfili : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private static readonly string[] Anahtarlar =
        {
            "Üye No", "Ad Soyad", "Yaş / Cinsiyet", "Telefon", "Tercih saati", "Antrenör",
            "Üyelik", "Bitiş", "Toplam ödeme", "Bu ay devam", "Son ölçüm"
        };

        private static readonly string[] SekmeAdlari = { "Ödemeler", "Girişler", "Ölçümler", "Program", "Dersler" };

        private TextBox txtAra;
        private Label lblBilgi;
        private readonly Label[] degerler = new Label[Anahtarlar.Length];
        private readonly RoundedButton[] sekmeler = new RoundedButton[SekmeAdlari.Length];
        private DataGridView grid;

        private int _uyeId = -1;
        private int _sekme = 0;

        public FrmUyeProfili()
        {
            Text = "TORA GYM - Üye Profili";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            BuildTopPanel();
            BuildInfoPanel();
            BuildTabPanel();
            BuildBottomBar();
            SekmeyiSec(0);
        }

        // ---------------- Üst panel: arama ----------------
        private void BuildTopPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 945, 84), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(MakeLabel("Üye No / Ad", 24, 10));
            txtAra = new TextBox
            {
                Bounds = new Rectangle(22, 34, 330, 32),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtAra.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UyeAra(); }
            };
            p.Controls.Add(txtAra);

            var btn = new RoundedButton { Text = "Profili Göster", Bounds = new Rectangle(370, 32, 160, 36) };
            btn.BackColor = p.BackColor;
            btn.Click += (s, e) => UyeAra();
            p.Controls.Add(btn);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(550, 34, 380, 36)
            };
            p.Controls.Add(lblBilgi);
        }

        // ---------------- Sol panel: üye bilgileri ----------------
        private void BuildInfoPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 114, 340, 426), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÜYE BİLGİLERİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 34)
            });

            for (int i = 0; i < Anahtarlar.Length; i++)
            {
                int y = 56 + i * 32;
                p.Controls.Add(new Label
                {
                    Text = Anahtarlar[i],
                    ForeColor = Color.LightGray,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 9.5F),
                    AutoSize = false,
                    Bounds = new Rectangle(18, y, 112, 26),
                    TextAlign = ContentAlignment.MiddleLeft
                });

                degerler[i] = new Label
                {
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    AutoSize = false,
                    Bounds = new Rectangle(132, y, 200, 26),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "-"
                };
                p.Controls.Add(degerler[i]);
            }
        }

        // ---------------- Sağ panel: sekmeler ve tablo ----------------
        private void BuildTabPanel()
        {
            var p = new Panel { Bounds = new Rectangle(370, 114, 595, 426), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            for (int i = 0; i < SekmeAdlari.Length; i++)
            {
                int indeks = i;
                sekmeler[i] = new RoundedButton
                {
                    Text = SekmeAdlari[i],
                    Bounds = new Rectangle(12 + i * 115, 12, 110, 36),
                    BackColor = p.BackColor
                };
                sekmeler[i].Click += (s, e) => SekmeyiSec(indeks);
                p.Controls.Add(sekmeler[i]);
            }

            grid = new DataGridView
            {
                Bounds = new Rectangle(12, 58, p.Width - 24, p.Height - 70),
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
            grid.DefaultCellStyle.FormatProvider = TR;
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
            alt.Controls.Add(MakeBtn("Yenile", (s, e) => { if (_uyeId != -1) { ProfiliYukle(); SekmeyiYukle(); } }), 1, 0);
            alt.Controls.Add(MakeBtn("Kapat", (s, e) => Close()), 2, 0);
            Controls.Add(alt);
        }

        // ---------------- Üye arama ----------------
        private void UyeAra()
        {
            lblBilgi.Text = "";
            string giris = txtAra.Text.Trim();
            if (giris == "")
            {
                lblBilgi.Text = "Üye numarası veya ad girin.";
                return;
            }

            DataTable bulunan;
            int no;
            if (int.TryParse(giris, out no))
            {
                bulunan = Veritabani.Sorgula("SELECT UyeId FROM Uyeler WHERE UyeId=@id" + Oturum.UyeFiltre("Uyeler"),
                    new SQLiteParameter("@id", no));
            }
            else
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId FROM Uyeler WHERE AdSoyad LIKE @ad" + Oturum.UyeFiltre("Uyeler") + " ORDER BY AdSoyad",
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
            txtAra.Text = _uyeId.ToString();
            ProfiliYukle();
            SekmeyiYukle();
        }

        // ---------------- Profil bilgileri ----------------
        private string Tek(string sql, params SQLiteParameter[] p)
        {
            DataTable t = Veritabani.Sorgula(sql, p);
            if (t.Rows.Count == 0 || t.Rows[0][0] == DBNull.Value) return "";
            return Convert.ToString(t.Rows[0][0]);
        }

        private void ProfiliYukle()
        {
            DataTable u = Veritabani.Sorgula(
                "SELECT AdSoyad, IFNULL(Telefon, '') AS Telefon, DogumTarihi, IFNULL(Cinsiyet, '') AS Cinsiyet, " +
                "IFNULL(Zamanlama, '') AS Zamanlama FROM Uyeler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            if (u.Rows.Count == 0) return;
            DataRow r = u.Rows[0];

            string yas = "-";
            DateTime dogum;
            if (DateTime.TryParseExact(Convert.ToString(r["DogumTarihi"]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out dogum))
            {
                int y = DateTime.Today.Year - dogum.Year;
                if (dogum.Date > DateTime.Today.AddYears(-y)) y--;
                yas = y.ToString();
            }

            degerler[0].Text = _uyeId.ToString();
            degerler[1].Text = Convert.ToString(r["AdSoyad"]);
            degerler[2].Text = yas + " / " + Convert.ToString(r["Cinsiyet"]);
            degerler[3].Text = Convert.ToString(r["Telefon"]);
            degerler[4].Text = Convert.ToString(r["Zamanlama"]);

            string antrenor = Tek(
                @"SELECT a.AdSoyad FROM UyeAntrenorler ua
                  INNER JOIN Antrenorler a ON a.AntrenorId = ua.AntrenorId WHERE ua.UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            degerler[5].Text = antrenor == "" ? "Atanmamış" : antrenor;

            // Üyelik durumu
            string son = Tek("SELECT MAX(Bitis) FROM Uyelikler WHERE UyeId=@id", new SQLiteParameter("@id", _uyeId));
            DateTime bitis;
            if (son != "" && DateTime.TryParseExact(son, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out bitis))
            {
                int kalan = (bitis - DateTime.Today).Days;
                bool aktif = kalan >= 0;
                degerler[6].Text = aktif ? "Aktif" : "Süresi bitmiş";
                degerler[6].ForeColor = aktif ? Color.LightGreen : Color.IndianRed;
                degerler[7].Text = bitis.ToString("dd.MM.yyyy") +
                                   (aktif ? " (" + kalan + " gün)" : " (" + (-kalan) + " gün önce)");
            }
            else
            {
                degerler[6].Text = "Üyeliği yok";
                degerler[6].ForeColor = Color.LightGray;
                degerler[7].Text = "-";
            }

            string toplam = Tek("SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE UyeId=@id",
                new SQLiteParameter("@id", _uyeId));
            degerler[8].Text = (toplam == "" ? 0m : Convert.ToDecimal(toplam)).ToString("N2", TR) + " ₺";

            string ay = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            degerler[9].Text = Tek(
                "SELECT COUNT(DISTINCT substr(GirisZamani, 1, 10)) FROM Yoklamalar WHERE UyeId=@id AND substr(GirisZamani, 1, 7) = @ay",
                new SQLiteParameter("@id", _uyeId), new SQLiteParameter("@ay", ay)) + " gün";

            DataTable olcum = Veritabani.Sorgula(
                "SELECT KiloKg, Bmi FROM Olcumler WHERE UyeId=@id ORDER BY Tarih DESC, OlcumId DESC LIMIT 1",
                new SQLiteParameter("@id", _uyeId));
            degerler[10].Text = olcum.Rows.Count == 0
                ? "Ölçüm yok"
                : Convert.ToDouble(olcum.Rows[0]["KiloKg"]).ToString("0.#", TR) + " kg (BMI " +
                  Convert.ToDouble(olcum.Rows[0]["Bmi"]).ToString("0.0", TR) + ")";
        }

        // ---------------- Sekmeler ----------------
        private void SekmeyiSec(int indeks)
        {
            _sekme = indeks;
            for (int i = 0; i < sekmeler.Length; i++)
            {
                sekmeler[i].ForeColor = i == indeks ? GymTheme.Orange : Color.White;
                sekmeler[i].Font = new Font("Segoe UI", 10.5F, i == indeks ? FontStyle.Bold : FontStyle.Regular);
                sekmeler[i].Invalidate();
            }
            SekmeyiYukle();
        }

        private void SekmeyiYukle()
        {
            if (_uyeId == -1)
            {
                grid.DataSource = null;
                return;
            }

            var id = new SQLiteParameter("@id", _uyeId);
            string sql;
            switch (_sekme)
            {
                case 0:
                    sql = @"SELECT strftime('%d.%m.%Y %H:%M', Tarih) AS ""Tarih"", IFNULL(PaketAd, '-') AS ""Paket"",
                                   IFNULL(OdemeTuru, '-') AS ""Tür"", Tutar AS ""Tutar""
                            FROM Odemeler WHERE UyeId=@id ORDER BY OdemeId DESC";
                    break;
                case 1:
                    sql = @"SELECT strftime('%d.%m.%Y', GirisZamani) AS ""Tarih"", strftime('%H:%M', GirisZamani) AS ""Giriş"", IFNULL(strftime('%H:%M', CikisZamani), '-') AS ""Çıkış""
                            FROM Yoklamalar WHERE UyeId=@id ORDER BY YoklamaId DESC LIMIT 100";
                    break;
                case 2:
                    sql = @"SELECT strftime('%d.%m.%Y', Tarih) AS ""Tarih"", BoyCm AS ""Boy"", KiloKg AS ""Kilo"",
                                   YagOrani AS ""Yağ %"", Bmi AS ""BMI"", Aciklama AS ""Not""
                            FROM Olcumler WHERE UyeId=@id ORDER BY Tarih DESC, OlcumId DESC";
                    break;
                case 3:
                    sql = @"SELECT Gun AS ""Gün"", Hareket AS ""Hareket"", SetSayisi || ' x ' || Tekrar AS ""Set x Tekrar""
                            FROM AntrenmanProgramlari WHERE UyeId=@id
                            ORDER BY CASE Gun
                                WHEN 'Pazartesi' THEN 1 WHEN 'Salı' THEN 2 WHEN 'Çarşamba' THEN 3
                                WHEN 'Perşembe' THEN 4 WHEN 'Cuma' THEN 5 WHEN 'Cumartesi' THEN 6
                                ELSE 7 END, ProgramId";
                    break;
                default:
                    sql = @"SELECT strftime('%d.%m.%Y', r.Tarih) AS ""Tarih"", d.Ad AS ""Ders"", d.Saat AS ""Saat"",
                                   IFNULL(a.AdSoyad, '-') AS ""Antrenör""
                            FROM Rezervasyonlar r
                            INNER JOIN Dersler d ON d.DersId = r.DersId
                            LEFT JOIN Antrenorler a ON a.AntrenorId = d.AntrenorId
                            WHERE r.UyeId=@id ORDER BY r.Tarih DESC";
                    break;
            }

            try
            {
                grid.DataSource = Veritabani.Sorgula(sql, id);
                if (_sekme == 0 && grid.Columns["Tutar"] != null) grid.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

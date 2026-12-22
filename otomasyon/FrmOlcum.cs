using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace otomasyon
{
    // Üye ölçüm ve BMI: boy, kilo, yağ oranı kaydeder; BMI ve tahmini kaloriyi hesaplar; gelişimi grafikte gösterir.
    public class FrmOlcum : Form
    {
        private static readonly CultureInfo TR = new CultureInfo("tr-TR");

        private class Nokta
        {
            public DateTime Zaman;
            public double Kilo;
        }

        private static readonly double[] AktiviteKatsayi = { 1.2, 1.375, 1.55, 1.725 };
        private static readonly int[] HedefKalori = { -500, 0, 400 };

        private TextBox txtUyeNo, txtAd, txtBoy, txtKilo, txtYag, txtAciklama;
        private ComboBox cmbAktivite, cmbHedef;
        private Label lblBilgi, lblBmi, lblKalori;
        private Panel pnlGrafik;
        private DataGridView grid;

        private int _uyeId = -1;
        private string _cinsiyet = "";
        private DateTime _dogum = DateTime.MinValue;
        private double _sonBoy = 0;
        private readonly List<Nokta> _noktalar = new List<Nokta>();

        public FrmOlcum()
        {
            Text = "TORA GYM - Ölçüm / BMI";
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

        // ---------------- Sol panel: ölçüm formu ----------------
        private void BuildLeftPanel()
        {
            var p = new Panel { Bounds = new Rectangle(20, 20, 440, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "ÖLÇÜM / BMI",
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

            p.Controls.Add(MakeLabel("Ad Soyad", 32, 114));
            txtAd = MakeTextBox(30, 136, 380);
            txtAd.ReadOnly = true;
            p.Controls.Add(txtAd);

            p.Controls.Add(MakeLabel("Boy (cm)", 32, 178));
            txtBoy = MakeTextBox(30, 200, 110);
            txtBoy.TextChanged += (s, e) => Hesapla();
            p.Controls.Add(txtBoy);

            p.Controls.Add(MakeLabel("Kilo (kg)", 157, 178));
            txtKilo = MakeTextBox(155, 200, 110);
            txtKilo.TextChanged += (s, e) => Hesapla();
            p.Controls.Add(txtKilo);

            p.Controls.Add(MakeLabel("Yağ oranı (%)", 282, 178));
            txtYag = MakeTextBox(280, 200, 130);
            p.Controls.Add(txtYag);

            p.Controls.Add(MakeLabel("Aktivite düzeyi", 32, 244));
            cmbAktivite = MakeCombo(30, 266, 185);
            cmbAktivite.Items.AddRange(new object[] { "Hareketsiz", "Hafif aktif", "Orta aktif", "Çok aktif" });
            cmbAktivite.SelectedIndex = 1;
            cmbAktivite.SelectedIndexChanged += (s, e) => Hesapla();
            p.Controls.Add(cmbAktivite);

            p.Controls.Add(MakeLabel("Hedef", 232, 244));
            cmbHedef = MakeCombo(225, 266, 185);
            cmbHedef.Items.AddRange(new object[] { "Kilo ver", "Koru", "Kilo al" });
            cmbHedef.SelectedIndex = 1;
            cmbHedef.SelectedIndexChanged += (s, e) => Hesapla();
            p.Controls.Add(cmbHedef);

            p.Controls.Add(MakeLabel("Not / diyet önerisi", 32, 310));
            txtAciklama = new TextBox
            {
                Bounds = new Rectangle(30, 332, 380, 62),
                Font = new Font("Segoe UI", 11F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            p.Controls.Add(txtAciklama);

            lblBilgi = new Label
            {
                ForeColor = Color.IndianRed,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 398, 400, 22)
            };
            p.Controls.Add(lblBilgi);

            lblBmi = new Label
            {
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 424, 400, 42)
            };
            p.Controls.Add(lblBmi);

            lblKalori = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Bounds = new Rectangle(20, 470, 400, 44)
            };
            p.Controls.Add(lblKalori);
        }

        // ---------------- Sağ panel: grafik ve geçmiş ----------------
        private void BuildRightPanel()
        {
            var p = new Panel { Bounds = new Rectangle(480, 20, 485, 520), BackColor = Color.FromArgb(18, 18, 18) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, p.Width - 3, p.Height - 3);
            Controls.Add(p);

            p.Controls.Add(new Label
            {
                Text = "GELİŞİM GEÇMİŞİ",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 10, p.Width, 36)
            });

            pnlGrafik = new Panel
            {
                Bounds = new Rectangle(15, 54, p.Width - 30, 175),
                BackColor = GymTheme.Dark
            };
            pnlGrafik.Paint += GrafikCiz;
            p.Controls.Add(pnlGrafik);

            grid = new DataGridView
            {
                Bounds = new Rectangle(15, 239, p.Width - 30, 225),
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
                Font = new Font("Segoe UI", 9.5F)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = GymTheme.Black;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = GymTheme.Orange;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GymTheme.Black;
            grid.DefaultCellStyle.BackColor = GymTheme.Dark;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = GymTheme.Orange;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.Columns.Add("id", "Id");
            grid.Columns.Add("tarih", "Tarih");
            grid.Columns.Add("boy", "Boy");
            grid.Columns.Add("kilo", "Kilo");
            grid.Columns.Add("yag", "Yağ %");
            grid.Columns.Add("bmi", "BMI");
            grid.Columns.Add("durum", "Durum");
            grid.Columns.Add("not", "Not");
            grid.Columns["id"].Visible = false;
            grid.Columns["tarih"].FillWeight = 95;
            grid.Columns["boy"].FillWeight = 45;
            grid.Columns["kilo"].FillWeight = 45;
            grid.Columns["yag"].FillWeight = 50;
            grid.Columns["bmi"].FillWeight = 50;
            grid.Columns["durum"].FillWeight = 80;
            grid.Columns["not"].FillWeight = 190;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            p.Controls.Add(grid);

            p.Controls.Add(new Label
            {
                Text = "Değerler tahminidir, tıbbi tavsiye değildir.",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(15, 472, p.Width - 30, 30)
            });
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
            alt.Controls.Add(MakeBtn("Ölçümü Kaydet", (s, e) => OlcumKaydet()), 1, 0);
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
            _cinsiyet = "";
            _dogum = DateTime.MinValue;
            _sonBoy = 0;
            txtAd.Clear();
            grid.Rows.Clear();
            _noktalar.Clear();
            pnlGrafik.Invalidate();

            string giris = txtUyeNo.Text.Trim();
            if (giris == "")
            {
                lblBilgi.Text = "Üye numarası veya ad girin.";
                Hesapla();
                return;
            }

            DataTable bulunan;
            int no;
            if (int.TryParse(giris, out no))
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad, Cinsiyet, DogumTarihi FROM Uyeler WHERE UyeId=@id" + Oturum.UyeFiltre("Uyeler"),
                    new SQLiteParameter("@id", no));
            }
            else
            {
                bulunan = Veritabani.Sorgula(
                    "SELECT UyeId, AdSoyad, Cinsiyet, DogumTarihi FROM Uyeler WHERE AdSoyad LIKE @ad" + Oturum.UyeFiltre("Uyeler") + " ORDER BY AdSoyad",
                    new SQLiteParameter("@ad", "%" + giris + "%"));
            }

            if (bulunan.Rows.Count == 0)
            {
                lblBilgi.Text = "Üye bulunamadı.";
                Hesapla();
                return;
            }
            if (bulunan.Rows.Count > 1)
            {
                lblBilgi.Text = bulunan.Rows.Count + " üye bulundu, adı tamamlayın ya da üye numarası girin.";
                Hesapla();
                return;
            }

            DataRow r = bulunan.Rows[0];
            _uyeId = Convert.ToInt32(r["UyeId"]);
            txtAd.Text = r["AdSoyad"].ToString();
            txtUyeNo.Text = _uyeId.ToString();
            _cinsiyet = Convert.ToString(r["Cinsiyet"]);

            DateTime d;
            if (DateTime.TryParseExact(Convert.ToString(r["DogumTarihi"]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                _dogum = d;
            }

            GecmisiYukle();
            if (_sonBoy > 0) txtBoy.Text = _sonBoy.ToString("0.#", TR); // boy genelde değişmez, hazır gelsin
            Hesapla();
        }

        private static DateTime ZamanCoz(string metin)
        {
            DateTime z;
            if (DateTime.TryParseExact(metin, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out z))
            {
                return z;
            }
            return DateTime.MinValue;
        }

        private void GecmisiYukle()
        {
            DataTable t = Veritabani.Sorgula(
                "SELECT OlcumId, Tarih, BoyCm, KiloKg, YagOrani, Bmi, Aciklama FROM Olcumler " +
                "WHERE UyeId=@id ORDER BY Tarih DESC, OlcumId DESC",
                new SQLiteParameter("@id", _uyeId));

            grid.Rows.Clear();
            _noktalar.Clear();
            _sonBoy = 0;

            foreach (DataRow r in t.Rows)
            {
                DateTime z = ZamanCoz(Convert.ToString(r["Tarih"]));
                double boy = Convert.ToDouble(r["BoyCm"]);
                double kilo = Convert.ToDouble(r["KiloKg"]);
                double bmi = Convert.ToDouble(r["Bmi"]);
                string yag = r["YagOrani"] == DBNull.Value
                    ? "-"
                    : Convert.ToDouble(r["YagOrani"]).ToString("0.#", TR);

                grid.Rows.Add(
                    r["OlcumId"].ToString(),
                    z.ToString("dd.MM.yyyy"),
                    boy.ToString("0.#", TR),
                    kilo.ToString("0.#", TR),
                    yag,
                    bmi.ToString("0.0", TR),
                    Kategori(bmi),
                    Convert.ToString(r["Aciklama"]));

                if (_sonBoy == 0) _sonBoy = boy; // ilk satır en yeni ölçüm
            }
            grid.ClearSelection();

            // Grafik eskiden yeniye doğru çizilir
            for (int i = t.Rows.Count - 1; i >= 0; i--)
            {
                _noktalar.Add(new Nokta
                {
                    Zaman = ZamanCoz(Convert.ToString(t.Rows[i]["Tarih"])),
                    Kilo = Convert.ToDouble(t.Rows[i]["KiloKg"])
                });
            }
            pnlGrafik.Invalidate();
        }

        private static string Kategori(double bmi)
        {
            if (bmi < 18.5) return "Zayıf";
            if (bmi < 25.0) return "Normal";
            if (bmi < 30.0) return "Fazla kilolu";
            return "Obez";
        }

        private static Color KategoriRenk(double bmi)
        {
            if (bmi < 18.5) return Color.LightSkyBlue;
            if (bmi < 25.0) return Color.LightGreen;
            if (bmi < 30.0) return Color.Orange;
            return Color.IndianRed;
        }

        private static bool SayiOku(string metin, out decimal deger)
        {
            return decimal.TryParse(metin.Trim().Replace('.', ','),
                NumberStyles.AllowDecimalPoint, TR, out deger);
        }

        private int Yas()
        {
            if (_dogum == DateTime.MinValue) return 0;
            int y = DateTime.Today.Year - _dogum.Year;
            if (_dogum.Date > DateTime.Today.AddYears(-y)) y--;
            return y;
        }

        private void Hesapla()
        {
            if (lblBmi == null || lblKalori == null || txtBoy == null || txtKilo == null ||
                cmbAktivite == null || cmbHedef == null) return;

            decimal boy = 0m, kilo = 0m;
            if (!SayiOku(txtBoy.Text, out boy) || !SayiOku(txtKilo.Text, out kilo) ||
                boy < 100 || boy > 250 || kilo < 20 || kilo > 300)
            {
                lblBmi.ForeColor = Color.LightGray;
                lblBmi.Text = "BMI: -";
                lblKalori.Text = "Boy ve kiloyu girince BMI ve tahmini kalori görünür.";
                return;
            }

            double bmi = Math.Round((double)kilo / Math.Pow((double)boy / 100.0, 2), 1);
            lblBmi.ForeColor = KategoriRenk(bmi);
            lblBmi.Text = "BMI: " + bmi.ToString("0.0", TR) + "  (" + Kategori(bmi) + ")";

            int yas = Yas();
            if (_uyeId == -1 || yas <= 0)
            {
                lblKalori.Text = "Kalori tahmini için önce üyeyi bulun.";
                return;
            }

            // Mifflin-St Jeor formülü (tahmini bazal metabolizma)
            double bmr = 10.0 * (double)kilo + 6.25 * (double)boy - 5.0 * yas +
                         (_cinsiyet == "Kadın" ? -161.0 : 5.0);
            double gunluk = bmr * AktiviteKatsayi[Math.Max(0, cmbAktivite.SelectedIndex)];
            double hedef = gunluk + HedefKalori[Math.Max(0, cmbHedef.SelectedIndex)];

            lblKalori.Text = "Günlük ihtiyaç ≈ " + Math.Round(gunluk).ToString("N0", TR) + " kcal" +
                             Environment.NewLine +
                             "Hedefe göre ≈ " + Math.Round(hedef).ToString("N0", TR) + " kcal";
        }

        private void OlcumKaydet()
        {
            lblBilgi.Text = "";
            if (_uyeId == -1)
            {
                lblBilgi.Text = "Önce üyeyi bulun ('Üye Ara' butonu).";
                return;
            }

            decimal boy = 0m, kilo = 0m, yag = 0m;
            if (!SayiOku(txtBoy.Text, out boy) || boy < 100 || boy > 250)
            {
                lblBilgi.Text = "Boy 100-250 cm arasında bir sayı olmalı.";
                return;
            }
            if (!SayiOku(txtKilo.Text, out kilo) || kilo < 20 || kilo > 300)
            {
                lblBilgi.Text = "Kilo 20-300 kg arasında bir sayı olmalı.";
                return;
            }
            bool yagVar = txtYag.Text.Trim() != "";
            if (yagVar && (!SayiOku(txtYag.Text, out yag) || yag < 3 || yag > 60))
            {
                lblBilgi.Text = "Yağ oranı 3-60 arasında olmalı (boş bırakabilirsiniz).";
                return;
            }

            double bmi = Math.Round((double)kilo / Math.Pow((double)boy / 100.0, 2), 1);
            string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            try
            {
                Veritabani.Calistir(
                    "INSERT INTO Olcumler (UyeId, Tarih, BoyCm, KiloKg, YagOrani, Bmi, Aciklama) " +
                    "VALUES (@u, @t, @b, @k, @y, @bmi, @a)",
                    new SQLiteParameter("@u", _uyeId),
                    new SQLiteParameter("@t", simdi),
                    new SQLiteParameter("@b", (double)boy),
                    new SQLiteParameter("@k", (double)kilo),
                    new SQLiteParameter("@y", yagVar ? (object)(double)yag : DBNull.Value),
                    new SQLiteParameter("@bmi", bmi),
                    new SQLiteParameter("@a", txtAciklama.Text.Trim()));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ölçüm kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                txtAd.Text + " için ölçüm kaydedildi." + Environment.NewLine +
                "BMI: " + bmi.ToString("0.0", TR) + " (" + Kategori(bmi) + ")",
                "Ölçüm Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtKilo.Clear();
            txtYag.Clear();
            txtAciklama.Clear();
            GecmisiYukle();
            Hesapla();
        }

        private void SeciliyiSil()
        {
            lblBilgi.Text = "";
            if (grid.SelectedRows.Count == 0)
            {
                lblBilgi.Text = "Önce tablodan bir ölçüm seçin.";
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili ölçüm silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            int id = Convert.ToInt32(grid.SelectedRows[0].Cells["id"].Value);
            Veritabani.Calistir("DELETE FROM Olcumler WHERE OlcumId=@id", new SQLiteParameter("@id", id));
            GecmisiYukle();
        }

        private void Temizle()
        {
            _uyeId = -1;
            _cinsiyet = "";
            _dogum = DateTime.MinValue;
            _sonBoy = 0;
            txtUyeNo.Clear();
            txtAd.Clear();
            txtBoy.Clear();
            txtKilo.Clear();
            txtYag.Clear();
            txtAciklama.Clear();
            cmbAktivite.SelectedIndex = 1;
            cmbHedef.SelectedIndex = 1;
            lblBilgi.Text = "";
            grid.Rows.Clear();
            _noktalar.Clear();
            pnlGrafik.Invalidate();
            Hesapla();
            txtUyeNo.Focus();
        }

        // ---------------- Grafik (kilo değişimi) ----------------
        private void GrafikCiz(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(GymTheme.Dark);

            int w = pnlGrafik.Width;
            int h = pnlGrafik.Height;

            using (var baslikFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var kucukFont = new Font("Segoe UI", 8.5F))
            {
                g.DrawString("Kilo değişimi (kg)", baslikFont, Brushes.White, 10, 6);

                if (_noktalar.Count < 2)
                {
                    TextRenderer.DrawText(g, "Grafik için en az 2 ölçüm gerekir.", kucukFont,
                        new Rectangle(0, 0, w, h), Color.LightGray,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    return;
                }

                double min = double.MaxValue, max = double.MinValue;
                foreach (Nokta n in _noktalar)
                {
                    if (n.Kilo < min) min = n.Kilo;
                    if (n.Kilo > max) max = n.Kilo;
                }
                if (max - min < 1.0) { min -= 1.0; max += 1.0; }
                else { min -= 0.5; max += 0.5; }

                int sol = 46, sag = w - 18, ust = 30, alt = h - 28;
                int adet = _noktalar.Count;

                using (var eksen = new Pen(Color.FromArgb(80, 80, 80), 1f))
                {
                    g.DrawLine(eksen, sol, ust, sol, alt);
                    g.DrawLine(eksen, sol, alt, sag, alt);
                }

                g.DrawString(max.ToString("0.#", TR), kucukFont, Brushes.LightGray, 4, ust - 7);
                g.DrawString(min.ToString("0.#", TR), kucukFont, Brushes.LightGray, 4, alt - 9);
                g.DrawString(_noktalar[0].Zaman.ToString("dd.MM"), kucukFont, Brushes.LightGray, sol - 10, alt + 5);
                g.DrawString(_noktalar[adet - 1].Zaman.ToString("dd.MM"), kucukFont, Brushes.LightGray, sag - 28, alt + 5);

                var noktalar = new PointF[adet];
                for (int i = 0; i < adet; i++)
                {
                    float x = sol + i * (float)(sag - sol) / (adet - 1);
                    float y = alt - (float)((_noktalar[i].Kilo - min) / (max - min)) * (alt - ust);
                    noktalar[i] = new PointF(x, y);
                }

                using (var kalem = new Pen(GymTheme.Orange, 2.5f))
                using (var firca = new SolidBrush(GymTheme.Orange))
                {
                    g.DrawLines(kalem, noktalar);
                    foreach (PointF nk in noktalar)
                    {
                        g.FillEllipse(firca, nk.X - 4, nk.Y - 4, 8, 8);
                    }
                }

                PointF son = noktalar[adet - 1];
                g.DrawString(_noktalar[adet - 1].Kilo.ToString("0.#", TR), baslikFont, Brushes.White,
                    son.X - 22, Math.Max(ust - 4, son.Y - 22));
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

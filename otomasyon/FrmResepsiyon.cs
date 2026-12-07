using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace otomasyon
{
    public class FrmResepsiyon : Form
    {
        private readonly string _kullanici;
        private Label lblHosgeldin, lblSaat;
        private Timer saatTimer;

        public FrmResepsiyon(string kullanici)
        {
            _kullanici = kullanici;

            Text = "TORA GYM - Resepsiyon";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg");

            // ---- Üst bilgi şeridi ----
            lblHosgeldin = new Label
            {
                Text = "Hoş geldiniz, " + _kullanici,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(20, 15, 400, 36)
            };
            Controls.Add(lblHosgeldin);

            lblSaat = new Label
            {
                ForeColor = GymTheme.Orange,
                BackColor = Color.FromArgb(150, 0, 0, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Bounds = new Rectangle(ClientSize.Width - 270, 15, 250, 36)
            };
            Controls.Add(lblSaat);

            saatTimer = new Timer { Interval = 1000 };
            saatTimer.Tick += (s, e) => lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
            saatTimer.Start();
            lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");

            // ---- Alt buton şeridi ----
            var alt = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = GymTheme.Black,
                ColumnCount = 8,
                RowCount = 1,
                Padding = new Padding(10, 10, 10, 10)
            };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));   // logo
            for (int i = 0; i < 6; i++) alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));   // çıkış
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var logo = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = GymTheme.Black
            };
            // Programın klasörüne logo.png koyarsanız burada görünür (yoksa boş kalır).
            try
            {
                string logoYolu = Path.Combine(Application.StartupPath, "logo.png");
                if (File.Exists(logoYolu)) logo.Image = Image.FromFile(logoYolu);
            }
            catch { }
            alt.Controls.Add(logo, 0, 0);

            alt.Controls.Add(MakeBtn("Yoklama", (s, e) => FormAc(new FrmYoklama())), 1, 0);
            alt.Controls.Add(MakeBtn("Ders Kaydı", (s, e) => FormAc(new FrmDersKaydi())), 2, 0);
            alt.Controls.Add(MakeBtn("Mini Shop", (s, e) => FormAc(new FrmMiniShop())), 3, 0);
            alt.Controls.Add(MakeBtn("Ödeme", (s, e) => FormAc(new FrmOdeme())), 4, 0);
            alt.Controls.Add(MakeBtn("Üye Güncelle", (s, e) => FormAc(new FrmUyeGuncelle())), 5, 0);
            alt.Controls.Add(MakeBtn("Yeni Üye", (s, e) => FormAc(new FrmUyeEkle())), 6, 0);
            alt.Controls.Add(MakeBtn("Çıkış", (s, e) => Close()), 7, 0);

            Controls.Add(alt);
        }

        private void FormAc(Form f)
        {
            using (f)
            {
                f.ShowDialog(this);
            }
        }

        private void MiniShopBilgi()
        {
            MessageBox.Show("Mini Shop (ürün satışı) modülü yakında eklenecek.",
                "Mini Shop", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private RoundedButton MakeBtn(string text, EventHandler onClick)
        {
            var b = new RoundedButton { Text = text, Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            b.Click += onClick;
            return b;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (saatTimer != null) saatTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}

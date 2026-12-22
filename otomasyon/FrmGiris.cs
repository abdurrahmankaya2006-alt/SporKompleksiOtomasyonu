using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace otomasyon
{
    // Tek giriş ekranı: kullanıcının rolünü veritabanından okur ve ilgili panele yönlendirir.
    public class FrmGiris : Form
    {
        private TextBox txtKullanici, txtSifre;
        private CheckBox chkGoster;
        private RoundedButton btnGiris;
        private Label lblHata;

        public FrmGiris()
        {
            Text = "TORA GYM - Giriş";
            ClientSize = new Size(985, 636);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            GymTheme.ApplyBackground(this, "salon.jpg"); // exe klasöründe salon.jpg varsa arka plan olur

            // Ortadaki yarı saydam giriş paneli
            var panel = new Panel { Width = 380, BackColor = Color.FromArgb(200, 0, 0, 0) };
            Controls.Add(panel);

            int y = 22;

            // Logo (exe klasöründe logo.png varsa gösterilir, daire şeklinde kesilir)
            try
            {
                string logoYolu = Path.Combine(Application.StartupPath, "logo.png");
                if (File.Exists(logoYolu))
                {
                    var logo = new PictureBox
                    {
                        Image = Image.FromFile(logoYolu),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.Transparent,
                        Bounds = new Rectangle((panel.Width - 100) / 2, y, 100, 100)
                    };
                    using (var gp = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        gp.AddEllipse(0, 0, 100, 100);
                        logo.Region = new Region(gp);
                    }
                    panel.Controls.Add(logo);
                    y += 112;
                }
            }
            catch { }

            panel.Controls.Add(new Label
            {
                Text = "TORA GYM",
                ForeColor = GymTheme.Orange,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, y, panel.Width, 40)
            });
            y += 38;

            panel.Controls.Add(new Label
            {
                Text = "PERSONEL GİRİŞİ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, y, panel.Width, 24)
            });
            y += 42;

            panel.Controls.Add(MakeLabel("Kullanıcı Adı", y));
            y += 25;
            txtKullanici = MakeTextBox(y, false);
            panel.Controls.Add(txtKullanici);
            y += 50;

            panel.Controls.Add(MakeLabel("Şifre", y));
            y += 25;
            txtSifre = MakeTextBox(y, true);
            panel.Controls.Add(txtSifre);
            y += 40;

            chkGoster = new CheckBox
            {
                Text = "Şifreyi göster",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Location = new Point(30, y)
            };
            chkGoster.CheckedChanged += (s, e) => txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
            panel.Controls.Add(chkGoster);
            y += 32;

            lblHata = new Label
            {
                ForeColor = Color.IndianRed,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(30, y, panel.Width - 60, 22)
            };
            panel.Controls.Add(lblHata);
            y += 28;

            btnGiris = new RoundedButton { Text = "Giriş Yap", Bounds = new Rectangle(30, y, panel.Width - 60, 48) };
            btnGiris.BackColor = Color.Black;
            btnGiris.Click += BtnGiris_Click;
            panel.Controls.Add(btnGiris);
            y += 48 + 25;

            panel.Height = y;
            panel.Location = new Point((ClientSize.Width - panel.Width) / 2,
                                       (ClientSize.Height - panel.Height) / 2);
            panel.Paint += (s, e) =>
                e.Graphics.DrawRectangle(new Pen(GymTheme.Orange, 2), 1, 1, panel.Width - 3, panel.Height - 3);

            AcceptButton = btnGiris; // Enter ile giriş
        }

        private Label MakeLabel(string text, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                Bounds = new Rectangle(32, y, 300, 22)
            };
        }

        private TextBox MakeTextBox(int y, bool password)
        {
            return new TextBox
            {
                Bounds = new Rectangle(30, y, 320, 30),
                Font = new Font("Segoe UI", 12F),
                BackColor = GymTheme.Dark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = password
            };
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string kadi = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;
            lblHata.Text = "";

            if (kadi == "" || sifre == "")
            {
                lblHata.Text = "Kullanıcı adı ve şifre giriniz.";
                return;
            }

            var sonuc = Veritabani.Sorgula(
                "SELECT Rol, AntrenorId FROM Kullanicilar WHERE KullaniciAdi = @k AND SifreHash = @s",
                new SQLiteParameter("@k", kadi),
                new SQLiteParameter("@s", Veritabani.Hashle(sifre)));

            if (sonuc.Rows.Count == 0)
            {
                lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            string rol = sonuc.Rows[0]["Rol"].ToString();
            Oturum.KullaniciAdi = kadi;
            Oturum.Rol = rol;
            Oturum.AntrenorId = sonuc.Rows[0]["AntrenorId"] == DBNull.Value
                ? 0 : Convert.ToInt32(sonuc.Rows[0]["AntrenorId"]);

            if (rol == "Admin")
            {
                var admin = new FrmAdmin(kadi);
                admin.FormClosed += (s, a) => GirisiSifirlaVeGoster();
                Hide();
                admin.Show();
            }
            else if (rol == "Resepsiyon")
            {
                var resepsiyon = new FrmResepsiyon(kadi);
                resepsiyon.FormClosed += (s, a) => GirisiSifirlaVeGoster();
                Hide();
                resepsiyon.Show();
            }
            else if (rol == "Antrenor")
            {
                if (Oturum.AntrenorId == 0)
                {
                    lblHata.Text = "Bu kullanıcıya antrenör kaydı bağlı değil.";
                    return;
                }
                var antrenor = new FrmAntrenorPaneli(kadi);
                antrenor.FormClosed += (s, a) => GirisiSifirlaVeGoster();
                Hide();
                antrenor.Show();
            }
            else
            {
                lblHata.Text = "Bu rol için panel henüz hazır değil.";
            }
        }

        private void GirisiSifirlaVeGoster()
        {
            txtSifre.Clear();
            chkGoster.Checked = false;
            lblHata.Text = "";
            Show();
            txtKullanici.Focus();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace otomasyon
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

       
          private void btnLogin_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kadi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre girin.");
                return;
            }

            var sonuc = Veritabani.Sorgula(
                "SELECT Rol FROM Kullanicilar WHERE KullaniciAdi = @k AND SifreHash = @s",
                new SQLiteParameter("@k", kadi),
                new SQLiteParameter("@s", Veritabani.Hashle(sifre)));

            if (sonuc.Rows.Count == 0)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                return;
            }

            string rol = sonuc.Rows[0]["Rol"].ToString();
            Oturum.KullaniciAdi = kadi;
            Oturum.Rol = rol;

            if (rol == "Resepsiyon")
            {
                FrmResepsiyon resepsiyon = new FrmResepsiyon(kadi);
                resepsiyon.FormClosed += (s, a) => { txtSifre.Clear(); this.Show(); };
                resepsiyon.Show();
                this.Hide();
                return;
            }

            anaSayfa ana = new anaSayfa();
            ana.FormClosed += (s, a) => Application.Exit();
            ana.Show();
            this.Hide();
        }
        

        private void lblKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
        }
    }
}

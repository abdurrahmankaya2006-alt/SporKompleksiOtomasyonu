using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otomasyon
{
    public partial class UyeleriGoruntule : Form
    {
        public UyeleriGoruntule()
        {
            InitializeComponent();
            Listele();
        }

        private void Listele()
        {
            string ara = "%" + txtArama.Text.Trim() + "%";

            DataTable tablo = Veritabani.Sorgula(
                @"SELECT UyeId, AdSoyad, Telefon, DogumTarihi,
                         (CAST(strftime('%Y','now') AS INTEGER) - CAST(strftime('%Y', DogumTarihi) AS INTEGER))
                         - (strftime('%m-%d','now') < strftime('%m-%d', DogumTarihi)) AS Yas,
                         Cinsiyet, AylikTutar, Zamanlama
                  FROM Uyeler
                  WHERE AdSoyad LIKE @ara OR Telefon LIKE @ara
                  ORDER BY AdSoyad",
                new SQLiteParameter("@ara", ara));

            dgvUyeler.DataSource = tablo;
            dgvUyeler.Columns["UyeId"].Visible = false;
            dgvUyeler.Columns["DogumTarihi"].Visible = false;
            dgvUyeler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvUyeler.Columns["Yas"].HeaderText = "Yaş";
            dgvUyeler.Columns["AylikTutar"].HeaderText = "Aylık Tutar";
            dgvUyeler.ClearSelection();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            Listele();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Aşağıdakiler boş, tasarım dosyası bunlara bağlı olduğu için silmeyin.
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
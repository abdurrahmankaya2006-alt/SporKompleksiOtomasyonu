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
    public partial class UyeEkle : Form
    {
        public UyeEkle()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen ad soyad girin.");
                return;
            }

            if (dtpDogumTarihi.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Lütfen geçerli bir doğum tarihi seçin.");
                return;
            }

            double tutar;
            if (!double.TryParse(txtAylikTutar.Text, out tutar) || tutar < 0)
            {
                MessageBox.Show("Aylık tutar geçerli bir sayı olmalı.");
                return;
            }

            if (cmbCinsiyet.SelectedIndex == -1 || cmbZamanlama.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen cinsiyet ve zamanlama seçin.");
                return;
            }

            Veritabani.Calistir(
                "INSERT INTO Uyeler (AdSoyad, Telefon, DogumTarihi, Cinsiyet, AylikTutar, Zamanlama) " +
                "VALUES (@ad, @tel, @dt, @cins, @tutar, @zaman)",
                new SQLiteParameter("@ad", txtAdSoyad.Text.Trim()),
                new SQLiteParameter("@tel", txtTelefon.Text.Trim()),
                new SQLiteParameter("@dt", dtpDogumTarihi.Value.ToString("yyyy-MM-dd")),
                new SQLiteParameter("@cins", cmbCinsiyet.Text),
                new SQLiteParameter("@tutar", tutar),
                new SQLiteParameter("@zaman", cmbZamanlama.Text));

            MessageBox.Show("Üye eklendi.");
            btnReset_Click(sender, e);
        }
     
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtAylikTutar.Clear();
            dtpDogumTarihi.Value = DateTime.Today;
            cmbCinsiyet.SelectedIndex = -1;
            cmbZamanlama.SelectedIndex = -1;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dtpDogumTarihi_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}
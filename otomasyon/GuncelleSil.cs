using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otomasyon
{
    public partial class GuncelleSil : Form
    {
        private int secilenId = -1;

        public GuncelleSil()
        {
            InitializeComponent();
            Listele();
            if (Oturum.Rol != "Admin") btnSil.Visible = false;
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
            dgvUyeler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvUyeler.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
            dgvUyeler.Columns["AylikTutar"].HeaderText = "Aylık Tutar";
            dgvUyeler.ClearSelection();
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = dgvUyeler.Rows[e.RowIndex];

            secilenId = Convert.ToInt32(satir.Cells["UyeId"].Value);
            txtAdSoyad.Text = satir.Cells["AdSoyad"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtAylikTutar.Text = satir.Cells["AylikTutar"].Value.ToString();
            dtpDogumTarihi.Value = DateTime.ParseExact(
                satir.Cells["DogumTarihi"].Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            cmbCinsiyet.SelectedIndex = cmbCinsiyet.FindStringExact(satir.Cells["Cinsiyet"].Value.ToString());
            cmbZamanlama.SelectedIndex = cmbZamanlama.FindStringExact(satir.Cells["Zamanlama"].Value.ToString());
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Önce tablodan bir üye seçin.");
                return;
            }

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
                "UPDATE Uyeler SET AdSoyad=@ad, Telefon=@tel, DogumTarihi=@dt, " +
                "Cinsiyet=@cins, AylikTutar=@tutar, Zamanlama=@zaman WHERE UyeId=@id",
                new SQLiteParameter("@ad", txtAdSoyad.Text.Trim()),
                new SQLiteParameter("@tel", txtTelefon.Text.Trim()),
                new SQLiteParameter("@dt", dtpDogumTarihi.Value.ToString("yyyy-MM-dd")),
                new SQLiteParameter("@cins", cmbCinsiyet.Text),
                new SQLiteParameter("@tutar", tutar),
                new SQLiteParameter("@zaman", cmbZamanlama.Text),
                new SQLiteParameter("@id", secilenId));

            MessageBox.Show("Üye güncellendi.");
            Listele();
            btnTemizle_Click(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Önce tablodan bir üye seçin.");
                return;
            }

            DataTable odemeSayisi = Veritabani.Sorgula(
                "SELECT COUNT(*) FROM Odemeler WHERE UyeId=@id",
                new SQLiteParameter("@id", secilenId));
            if (Convert.ToInt32(odemeSayisi.Rows[0][0]) > 0)
            {
                MessageBox.Show("Bu üyenin ödeme kayıtları var, silinemez.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili üye silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM Uyeler WHERE UyeId=@id",
                new SQLiteParameter("@id", secilenId));

            MessageBox.Show("Üye silindi.");
            Listele();
            btnTemizle_Click(sender, e);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            secilenId = -1;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtAylikTutar.Clear();
            dtpDogumTarihi.Value = DateTime.Today;
            cmbCinsiyet.SelectedIndex = -1;
            cmbZamanlama.SelectedIndex = -1;
            dgvUyeler.ClearSelection();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        // Aşağıdakiler boş, tasarım dosyası bunlara bağlı olduğu için silmeyin.
        private void GuncelleSil_Load(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }
    }
}
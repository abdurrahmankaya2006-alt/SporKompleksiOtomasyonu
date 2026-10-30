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
    public partial class Odeme : Form
    {
        public Odeme()
        {
            InitializeComponent();
            UyeleriYukle();
            Listele();
        }

        private void UyeleriYukle()
        {
            DataTable uyeler = Veritabani.Sorgula(
                "SELECT UyeId, AdSoyad, AylikTutar FROM Uyeler ORDER BY AdSoyad");

            cmbUye.DataSource = uyeler;
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "UyeId";
            cmbUye.SelectedIndex = -1;
            txtTutar.Clear();
        }

        private void Listele()
        {
            DataTable tablo = Veritabani.Sorgula(
                @"SELECT o.OdemeId, u.AdSoyad, o.Tarih, o.Tutar
                  FROM Odemeler o
                  INNER JOIN Uyeler u ON u.UyeId = o.UyeId
                  ORDER BY o.Tarih DESC, o.OdemeId DESC");

            dgvOdemeler.DataSource = tablo;
            dgvOdemeler.Columns["OdemeId"].Visible = false;
            dgvOdemeler.Columns["AdSoyad"].HeaderText = "Üye";
            dgvOdemeler.Columns["Tarih"].HeaderText = "Ödeme Tarihi";
            dgvOdemeler.Columns["Tutar"].HeaderText = "Tutar (₺)";
            dgvOdemeler.ClearSelection();

            dgvOdemeler.ColumnHeadersVisible = true;
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOdemeler.ColumnHeadersHeight = 40;
            dgvOdemeler.EnableHeadersVisualStyles = false;
            dgvOdemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkOrange;
            dgvOdemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            DataTable toplam = Veritabani.Sorgula("SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler");
            double toplamTutar = Convert.ToDouble(toplam.Rows[0][0]);
            lblToplam.Text = "Toplam: " + toplamTutar.ToString("N2") + " ₺";
        }

        private void cmbUye_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView satir = cmbUye.SelectedItem as DataRowView;
            if (satir == null) return;
            txtTutar.Text = satir["AylikTutar"].ToString();
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir üye seçin.");
                return;
            }

            double tutar;
            if (!double.TryParse(txtTutar.Text, out tutar) || tutar <= 0)
            {
                MessageBox.Show("Tutar geçerli ve sıfırdan büyük bir sayı olmalı.");
                return;
            }

            if (dtpTarih.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ödeme tarihi bugünden sonra olamaz.");
                return;
            }

            Veritabani.Calistir(
                "INSERT INTO Odemeler (UyeId, Tarih, Tutar) VALUES (@uye, @tarih, @tutar)",
                new SQLiteParameter("@uye", Convert.ToInt32(cmbUye.SelectedValue)),
                new SQLiteParameter("@tarih", dtpTarih.Value.ToString("yyyy-MM-dd")),
                new SQLiteParameter("@tutar", tutar));

            MessageBox.Show("Ödeme kaydedildi.");

            cmbUye.SelectedIndex = -1;
            txtTutar.Clear();
            dtpTarih.Value = DateTime.Today;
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

        // Aşağıdakiler boş, tasarım dosyası bunlara bağlı olabilir, silmeyin.
        private void txtTutar_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblToplam_Click(object sender, EventArgs e)
        {
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}
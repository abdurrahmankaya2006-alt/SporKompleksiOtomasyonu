using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otomasyon
{
    public partial class anaSayfa : Form
    {
        public anaSayfa()
        {
            InitializeComponent();
        }

        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            using (var form = new UyeEkle())
            {
                form.ShowDialog();
            }
        }

        private void btnGuncelleSil_Click(object sender, EventArgs e)
        {
            using (var form = new GuncelleSil())
            {
                form.ShowDialog();
            }
        }

        private void btnUyeListesi_Click(object sender, EventArgs e)
        {
            using (var form = new UyeleriGoruntule())
            {
                form.ShowDialog();
            }
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            using (var form = new Odeme())
            {
                form.ShowDialog();
            }
        }

        private void lblKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

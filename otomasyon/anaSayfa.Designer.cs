namespace otomasyon
{
    partial class anaSayfa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(anaSayfa));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnUyeEkle = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnUyeListesi = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnOdeme = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuncelleSil = new Guna.UI2.WinForms.Guna2Button();
            this.lblKapat = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(915, 586);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnUyeEkle
            // 
            this.btnUyeEkle.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnUyeEkle.BorderRadius = 10;
            this.btnUyeEkle.BorderThickness = 2;
            this.btnUyeEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyeEkle.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUyeEkle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUyeEkle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUyeEkle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUyeEkle.FillColor = System.Drawing.Color.Transparent;
            this.btnUyeEkle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUyeEkle.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnUyeEkle.HoverState.FillColor = System.Drawing.Color.DarkOrange;
            this.btnUyeEkle.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnUyeEkle.Location = new System.Drawing.Point(231, 11);
            this.btnUyeEkle.Name = "btnUyeEkle";
            this.btnUyeEkle.Size = new System.Drawing.Size(132, 53);
            this.btnUyeEkle.TabIndex = 1;
            this.btnUyeEkle.Text = "Üye Ekle";
            this.btnUyeEkle.Click += new System.EventHandler(this.btnUyeEkle_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.btnUyeListesi);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.btnOdeme);
            this.panel1.Controls.Add(this.btnUyeEkle);
            this.panel1.Controls.Add(this.btnGuncelleSil);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 504);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(915, 82);
            this.panel1.TabIndex = 2;
            // 
            // btnUyeListesi
            // 
            this.btnUyeListesi.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnUyeListesi.BorderRadius = 10;
            this.btnUyeListesi.BorderThickness = 2;
            this.btnUyeListesi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyeListesi.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUyeListesi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUyeListesi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUyeListesi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUyeListesi.FillColor = System.Drawing.Color.Transparent;
            this.btnUyeListesi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUyeListesi.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnUyeListesi.HoverState.FillColor = System.Drawing.Color.DarkOrange;
            this.btnUyeListesi.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnUyeListesi.Location = new System.Drawing.Point(568, 11);
            this.btnUyeListesi.Name = "btnUyeListesi";
            this.btnUyeListesi.Size = new System.Drawing.Size(132, 53);
            this.btnUyeListesi.TabIndex = 6;
            this.btnUyeListesi.Text = "Üye Listesi";
            this.btnUyeListesi.Click += new System.EventHandler(this.btnUyeListesi_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 8);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(185, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // btnOdeme
            // 
            this.btnOdeme.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnOdeme.BorderRadius = 10;
            this.btnOdeme.BorderThickness = 2;
            this.btnOdeme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdeme.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOdeme.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOdeme.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOdeme.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOdeme.FillColor = System.Drawing.Color.Transparent;
            this.btnOdeme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOdeme.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnOdeme.HoverState.FillColor = System.Drawing.Color.DarkOrange;
            this.btnOdeme.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnOdeme.Location = new System.Drawing.Point(738, 11);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(132, 53);
            this.btnOdeme.TabIndex = 5;
            this.btnOdeme.Text = "Ödeme";
            this.btnOdeme.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // btnGuncelleSil
            // 
            this.btnGuncelleSil.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnGuncelleSil.BorderRadius = 10;
            this.btnGuncelleSil.BorderThickness = 2;
            this.btnGuncelleSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelleSil.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuncelleSil.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuncelleSil.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuncelleSil.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuncelleSil.FillColor = System.Drawing.Color.Transparent;
            this.btnGuncelleSil.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuncelleSil.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnGuncelleSil.HoverState.FillColor = System.Drawing.Color.DarkOrange;
            this.btnGuncelleSil.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnGuncelleSil.Location = new System.Drawing.Point(399, 11);
            this.btnGuncelleSil.Name = "btnGuncelleSil";
            this.btnGuncelleSil.Size = new System.Drawing.Size(132, 53);
            this.btnGuncelleSil.TabIndex = 3;
            this.btnGuncelleSil.Text = "Güncelle/Sil";
            this.btnGuncelleSil.Click += new System.EventHandler(this.btnGuncelleSil_Click);
            // 
            // lblKapat
            // 
            this.lblKapat.AutoSize = true;
            this.lblKapat.BackColor = System.Drawing.Color.Black;
            this.lblKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblKapat.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKapat.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblKapat.Location = new System.Drawing.Point(878, 0);
            this.lblKapat.Name = "lblKapat";
            this.lblKapat.Size = new System.Drawing.Size(37, 37);
            this.lblKapat.TabIndex = 20;
            this.lblKapat.Text = "X";
            this.lblKapat.Click += new System.EventHandler(this.lblKapat_Click);
            // 
            // anaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 586);
            this.Controls.Add(this.lblKapat);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "anaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "anaSayfa";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnUyeEkle;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnOdeme;
        private Guna.UI2.WinForms.Guna2Button btnGuncelleSil;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Guna.UI2.WinForms.Guna2Button btnUyeListesi;
        private System.Windows.Forms.Label lblKapat;
    }
}
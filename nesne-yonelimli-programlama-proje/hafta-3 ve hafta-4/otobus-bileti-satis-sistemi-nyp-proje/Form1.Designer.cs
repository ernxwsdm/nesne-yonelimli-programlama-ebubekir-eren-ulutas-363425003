using System;
using System.Drawing;
using System.Windows.Forms;

namespace otobus_bileti_satis_sistemi_nyp_proje
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUst = new Panel();
            this.btnBiletIptalAc = new Button();
            this.btnKoltukSec = new Button();
            this.btnSeferGuncelle = new Button();
            this.btnSeferEkle = new Button();
            this.lblBaslik = new Label();
            this.dgvSeferler = new DataGridView();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).BeginInit();
            this.SuspendLayout();

            this.pnlUst.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlUst.Controls.Add(this.btnBiletIptalAc);
            this.pnlUst.Controls.Add(this.btnKoltukSec);
            this.pnlUst.Controls.Add(this.btnSeferGuncelle);
            this.pnlUst.Controls.Add(this.btnSeferEkle);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(1160, 68);
            this.pnlUst.TabIndex = 0;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(18, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Otobüs Bileti Satış Sistemi";

            this.btnSeferEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSeferEkle.BackColor = Color.SeaGreen;
            this.btnSeferEkle.FlatStyle = FlatStyle.Flat;
            this.btnSeferEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeferEkle.ForeColor = Color.White;
            this.btnSeferEkle.Location = new Point(370, 16);
            this.btnSeferEkle.Name = "btnSeferEkle";
            this.btnSeferEkle.Size = new Size(175, 36);
            this.btnSeferEkle.TabIndex = 1;
            this.btnSeferEkle.Text = "+ Yeni Sefer Ekle";
            this.btnSeferEkle.UseVisualStyleBackColor = false;
            this.btnSeferEkle.Click += new EventHandler(this.btnSeferEkle_Click);

            this.btnSeferGuncelle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSeferGuncelle.BackColor = Color.RoyalBlue;
            this.btnSeferGuncelle.FlatStyle = FlatStyle.Flat;
            this.btnSeferGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeferGuncelle.ForeColor = Color.White;
            this.btnSeferGuncelle.Location = new Point(555, 16);
            this.btnSeferGuncelle.Name = "btnSeferGuncelle";
            this.btnSeferGuncelle.Size = new Size(200, 36);
            this.btnSeferGuncelle.TabIndex = 2;
            this.btnSeferGuncelle.Text = "Seçili Seferi Güncelle";
            this.btnSeferGuncelle.UseVisualStyleBackColor = false;
            this.btnSeferGuncelle.Click += new EventHandler(this.btnSeferGuncelle_Click);

            this.btnKoltukSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKoltukSec.BackColor = Color.DarkOrange;
            this.btnKoltukSec.FlatStyle = FlatStyle.Flat;
            this.btnKoltukSec.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKoltukSec.ForeColor = Color.White;
            this.btnKoltukSec.Location = new Point(765, 16);
            this.btnKoltukSec.Name = "btnKoltukSec";
            this.btnKoltukSec.Size = new Size(215, 36);
            this.btnKoltukSec.TabIndex = 3;
            this.btnKoltukSec.Text = "Koltuk Seç / Bilet Kes";
            this.btnKoltukSec.UseVisualStyleBackColor = false;
            this.btnKoltukSec.Click += new EventHandler(this.btnKoltukSec_Click);

            this.btnBiletIptalAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBiletIptalAc.BackColor = Color.Crimson;
            this.btnBiletIptalAc.FlatStyle = FlatStyle.Flat;
            this.btnBiletIptalAc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnBiletIptalAc.ForeColor = Color.White;
            this.btnBiletIptalAc.Location = new Point(990, 16);
            this.btnBiletIptalAc.Name = "btnBiletIptalAc";
            this.btnBiletIptalAc.Size = new Size(155, 36);
            this.btnBiletIptalAc.TabIndex = 4;
            this.btnBiletIptalAc.Text = "Bilet İptal / Log";
            this.btnBiletIptalAc.UseVisualStyleBackColor = false;
            this.btnBiletIptalAc.Click += new EventHandler(this.btnBiletIptalAc_Click);

            this.dgvSeferler.AllowUserToAddRows = false;
            this.dgvSeferler.AllowUserToDeleteRows = false;
            this.dgvSeferler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeferler.BackgroundColor = Color.White;
            this.dgvSeferler.ColumnHeadersHeight = 35;
            this.dgvSeferler.Dock = DockStyle.Fill;
            this.dgvSeferler.Location = new Point(0, 68);
            this.dgvSeferler.MultiSelect = false;
            this.dgvSeferler.Name = "dgvSeferler";
            this.dgvSeferler.ReadOnly = true;
            this.dgvSeferler.RowHeadersVisible = false;
            this.dgvSeferler.RowTemplate.Height = 30;
            this.dgvSeferler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeferler.Size = new Size(1160, 452);
            this.dgvSeferler.TabIndex = 1;

            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1160, 520);
            this.Controls.Add(this.dgvSeferler);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Otobüs Bileti Satış Otomasyonu";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).EndInit();
            this.ResumeLayout(false);
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private Button btnSeferEkle;
        private Button btnSeferGuncelle;
        private Button btnKoltukSec;
        private Button btnBiletIptalAc;
        private DataGridView dgvSeferler;
    }
}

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
            this.lblBaslik = new Label();
            this.pnlButonlar = new Panel();
            this.btnTestler = new Button();
            this.btnRaporlar = new Button();
            this.btnBiletIptalAc = new Button();
            this.btnKoltukSec = new Button();
            this.btnSeferGuncelle = new Button();
            this.btnSeferEkle = new Button();
            this.pnlFiltre = new Panel();
            this.lblSonucSayisi = new Label();
            this.btnFiltreTemizle = new Button();
            this.dtpTarihAra = new DateTimePicker();
            this.chkTarihFiltre = new CheckBox();
            this.txtVarisAra = new TextBox();
            this.lblVaris = new Label();
            this.txtKalkisAra = new TextBox();
            this.lblKalkis = new Label();
            this.dgvSeferler = new DataGridView();

            this.pnlUst.SuspendLayout();
            this.pnlButonlar.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).BeginInit();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(1160, 54);
            this.pnlUst.TabIndex = 0;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(18, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Otobüs Bileti Satış Sistemi";

            // pnlButonlar
            this.pnlButonlar.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlButonlar.Controls.Add(this.btnSeferEkle);
            this.pnlButonlar.Controls.Add(this.btnSeferGuncelle);
            this.pnlButonlar.Controls.Add(this.btnKoltukSec);
            this.pnlButonlar.Controls.Add(this.btnBiletIptalAc);
            this.pnlButonlar.Controls.Add(this.btnRaporlar);
            this.pnlButonlar.Controls.Add(this.btnTestler);
            this.pnlButonlar.Dock = DockStyle.Top;
            this.pnlButonlar.Location = new Point(0, 54);
            this.pnlButonlar.Name = "pnlButonlar";
            this.pnlButonlar.Size = new Size(1160, 52);
            this.pnlButonlar.TabIndex = 1;

            // btnSeferEkle
            this.btnSeferEkle.BackColor = Color.SeaGreen;
            this.btnSeferEkle.FlatStyle = FlatStyle.Flat;
            this.btnSeferEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeferEkle.ForeColor = Color.White;
            this.btnSeferEkle.Location = new Point(18, 8);
            this.btnSeferEkle.Name = "btnSeferEkle";
            this.btnSeferEkle.Size = new Size(170, 36);
            this.btnSeferEkle.TabIndex = 0;
            this.btnSeferEkle.Text = "+ Yeni Sefer Ekle";
            this.btnSeferEkle.UseVisualStyleBackColor = false;
            this.btnSeferEkle.Click += new EventHandler(this.btnSeferEkle_Click);

            // btnSeferGuncelle
            this.btnSeferGuncelle.BackColor = Color.RoyalBlue;
            this.btnSeferGuncelle.FlatStyle = FlatStyle.Flat;
            this.btnSeferGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeferGuncelle.ForeColor = Color.White;
            this.btnSeferGuncelle.Location = new Point(198, 8);
            this.btnSeferGuncelle.Name = "btnSeferGuncelle";
            this.btnSeferGuncelle.Size = new Size(200, 36);
            this.btnSeferGuncelle.TabIndex = 1;
            this.btnSeferGuncelle.Text = "Seçili Seferi Güncelle";
            this.btnSeferGuncelle.UseVisualStyleBackColor = false;
            this.btnSeferGuncelle.Click += new EventHandler(this.btnSeferGuncelle_Click);

            // btnKoltukSec
            this.btnKoltukSec.BackColor = Color.DarkOrange;
            this.btnKoltukSec.FlatStyle = FlatStyle.Flat;
            this.btnKoltukSec.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKoltukSec.ForeColor = Color.White;
            this.btnKoltukSec.Location = new Point(408, 8);
            this.btnKoltukSec.Name = "btnKoltukSec";
            this.btnKoltukSec.Size = new Size(210, 36);
            this.btnKoltukSec.TabIndex = 2;
            this.btnKoltukSec.Text = "Koltuk Seç / Bilet Kes";
            this.btnKoltukSec.UseVisualStyleBackColor = false;
            this.btnKoltukSec.Click += new EventHandler(this.btnKoltukSec_Click);

            // btnBiletIptalAc
            this.btnBiletIptalAc.BackColor = Color.Crimson;
            this.btnBiletIptalAc.FlatStyle = FlatStyle.Flat;
            this.btnBiletIptalAc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnBiletIptalAc.ForeColor = Color.White;
            this.btnBiletIptalAc.Location = new Point(628, 8);
            this.btnBiletIptalAc.Name = "btnBiletIptalAc";
            this.btnBiletIptalAc.Size = new Size(175, 36);
            this.btnBiletIptalAc.TabIndex = 3;
            this.btnBiletIptalAc.Text = "Bilet İptal / Log";
            this.btnBiletIptalAc.UseVisualStyleBackColor = false;
            this.btnBiletIptalAc.Click += new EventHandler(this.btnBiletIptalAc_Click);

            // btnRaporlar
            this.btnRaporlar.BackColor = Color.FromArgb(71, 85, 105);
            this.btnRaporlar.FlatStyle = FlatStyle.Flat;
            this.btnRaporlar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRaporlar.ForeColor = Color.White;
            this.btnRaporlar.Location = new Point(813, 8);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new Size(140, 36);
            this.btnRaporlar.TabIndex = 4;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new EventHandler(this.btnRaporlar_Click);

            // btnTestler
            this.btnTestler.BackColor = Color.FromArgb(15, 118, 110);
            this.btnTestler.FlatStyle = FlatStyle.Flat;
            this.btnTestler.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTestler.ForeColor = Color.White;
            this.btnTestler.Location = new Point(963, 8);
            this.btnTestler.Name = "btnTestler";
            this.btnTestler.Size = new Size(175, 36);
            this.btnTestler.TabIndex = 5;
            this.btnTestler.Text = "Otomatik Test (20)";
            this.btnTestler.UseVisualStyleBackColor = false;
            this.btnTestler.Click += new EventHandler(this.btnTestler_Click);

            // pnlFiltre
            this.pnlFiltre.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlFiltre.Controls.Add(this.lblSonucSayisi);
            this.pnlFiltre.Controls.Add(this.btnFiltreTemizle);
            this.pnlFiltre.Controls.Add(this.dtpTarihAra);
            this.pnlFiltre.Controls.Add(this.chkTarihFiltre);
            this.pnlFiltre.Controls.Add(this.txtVarisAra);
            this.pnlFiltre.Controls.Add(this.lblVaris);
            this.pnlFiltre.Controls.Add(this.txtKalkisAra);
            this.pnlFiltre.Controls.Add(this.lblKalkis);
            this.pnlFiltre.Dock = DockStyle.Top;
            this.pnlFiltre.Location = new Point(0, 106);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new Size(1160, 50);
            this.pnlFiltre.TabIndex = 2;

            // lblKalkis
            this.lblKalkis.AutoSize = true;
            this.lblKalkis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblKalkis.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblKalkis.Location = new Point(18, 16);
            this.lblKalkis.Name = "lblKalkis";
            this.lblKalkis.Text = "Kalkış:";

            // txtKalkisAra
            this.txtKalkisAra.Font = new Font("Segoe UI", 9.5F);
            this.txtKalkisAra.Location = new Point(72, 12);
            this.txtKalkisAra.Name = "txtKalkisAra";
            this.txtKalkisAra.Size = new Size(130, 24);
            this.txtKalkisAra.TabIndex = 0;
            this.txtKalkisAra.TextChanged += new EventHandler(this.txtFiltre_TextChanged);

            // lblVaris
            this.lblVaris.AutoSize = true;
            this.lblVaris.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblVaris.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblVaris.Location = new Point(216, 16);
            this.lblVaris.Name = "lblVaris";
            this.lblVaris.Text = "Varış:";

            // txtVarisAra
            this.txtVarisAra.Font = new Font("Segoe UI", 9.5F);
            this.txtVarisAra.Location = new Point(265, 12);
            this.txtVarisAra.Name = "txtVarisAra";
            this.txtVarisAra.Size = new Size(130, 24);
            this.txtVarisAra.TabIndex = 1;
            this.txtVarisAra.TextChanged += new EventHandler(this.txtFiltre_TextChanged);

            // chkTarihFiltre
            this.chkTarihFiltre.AutoSize = true;
            this.chkTarihFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkTarihFiltre.ForeColor = Color.FromArgb(30, 41, 59);
            this.chkTarihFiltre.Location = new Point(412, 14);
            this.chkTarihFiltre.Name = "chkTarihFiltre";
            this.chkTarihFiltre.TabIndex = 2;
            this.chkTarihFiltre.Text = "Tarih:";
            this.chkTarihFiltre.UseVisualStyleBackColor = true;
            this.chkTarihFiltre.CheckedChanged += new EventHandler(this.chkTarihFiltre_CheckedChanged);

            // dtpTarihAra
            this.dtpTarihAra.Enabled = false;
            this.dtpTarihAra.Font = new Font("Segoe UI", 9.5F);
            this.dtpTarihAra.Format = DateTimePickerFormat.Short;
            this.dtpTarihAra.Location = new Point(485, 12);
            this.dtpTarihAra.Name = "dtpTarihAra";
            this.dtpTarihAra.Size = new Size(135, 24);
            this.dtpTarihAra.TabIndex = 3;
            this.dtpTarihAra.ValueChanged += new EventHandler(this.dtpTarihAra_ValueChanged);

            // btnFiltreTemizle
            this.btnFiltreTemizle.BackColor = Color.SlateGray;
            this.btnFiltreTemizle.FlatStyle = FlatStyle.Flat;
            this.btnFiltreTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFiltreTemizle.ForeColor = Color.White;
            this.btnFiltreTemizle.Location = new Point(638, 9);
            this.btnFiltreTemizle.Name = "btnFiltreTemizle";
            this.btnFiltreTemizle.Size = new Size(115, 32);
            this.btnFiltreTemizle.TabIndex = 4;
            this.btnFiltreTemizle.Text = "Temizle";
            this.btnFiltreTemizle.UseVisualStyleBackColor = false;
            this.btnFiltreTemizle.Click += new EventHandler(this.btnFiltreTemizle_Click);

            // lblSonucSayisi
            this.lblSonucSayisi.AutoSize = true;
            this.lblSonucSayisi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblSonucSayisi.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblSonucSayisi.Location = new Point(772, 16);
            this.lblSonucSayisi.Name = "lblSonucSayisi";
            this.lblSonucSayisi.Text = "0 sefer";

            // dgvSeferler
            this.dgvSeferler.AllowUserToAddRows = false;
            this.dgvSeferler.AllowUserToDeleteRows = false;
            this.dgvSeferler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeferler.BackgroundColor = Color.White;
            this.dgvSeferler.ColumnHeadersHeight = 35;
            this.dgvSeferler.Dock = DockStyle.Fill;
            this.dgvSeferler.Location = new Point(0, 156);
            this.dgvSeferler.MultiSelect = false;
            this.dgvSeferler.Name = "dgvSeferler";
            this.dgvSeferler.ReadOnly = true;
            this.dgvSeferler.RowHeadersVisible = false;
            this.dgvSeferler.RowTemplate.Height = 30;
            this.dgvSeferler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeferler.Size = new Size(1160, 384);
            this.dgvSeferler.TabIndex = 3;

            // Form1
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1160, 540);
            this.Controls.Add(this.dgvSeferler);
            this.Controls.Add(this.pnlFiltre);
            this.Controls.Add(this.pnlButonlar);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Otobüs Bileti Satış Otomasyonu";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlButonlar.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).EndInit();
            this.ResumeLayout(false);
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private Panel pnlButonlar;
        private Button btnSeferEkle;
        private Button btnSeferGuncelle;
        private Button btnKoltukSec;
        private Button btnBiletIptalAc;
        private Button btnRaporlar;
        private Button btnTestler;
        private Panel pnlFiltre;
        private Label lblKalkis;
        private TextBox txtKalkisAra;
        private Label lblVaris;
        private TextBox txtVarisAra;
        private CheckBox chkTarihFiltre;
        private DateTimePicker dtpTarihAra;
        private Button btnFiltreTemizle;
        private Label lblSonucSayisi;
        private DataGridView dgvSeferler;
    }
}

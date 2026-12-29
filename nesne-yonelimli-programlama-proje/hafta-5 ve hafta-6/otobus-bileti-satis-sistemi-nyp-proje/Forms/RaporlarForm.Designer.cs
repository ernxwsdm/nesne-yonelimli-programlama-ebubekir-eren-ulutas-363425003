using System;
using System.Drawing;
using System.Windows.Forms;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    partial class RaporlarForm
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
            this.tabRaporlar = new TabControl();
            this.tabSeferRaporu = new TabPage();
            this.dgvSeferRapor = new DataGridView();
            this.pnlSeferAlt = new Panel();
            this.lblSeferOzet = new Label();
            this.pnlSeferUst = new Panel();
            this.btnSeferRaporYenile = new Button();
            this.lblSeferAciklama = new Label();
            this.tabGunlukRapor = new TabPage();
            this.dgvGunlukDetay = new DataGridView();
            this.lblDetayBaslik = new Label();
            this.dgvGunlukOzet = new DataGridView();
            this.pnlGunlukAlt = new Panel();
            this.lblGunlukOzet = new Label();
            this.pnlGunlukUst = new Panel();
            this.btnTumGunler = new Button();
            this.btnGunlukGetir = new Button();
            this.dtpGun = new DateTimePicker();
            this.lblTarih = new Label();

            this.pnlUst.SuspendLayout();
            this.tabRaporlar.SuspendLayout();
            this.tabSeferRaporu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferRapor)).BeginInit();
            this.pnlSeferAlt.SuspendLayout();
            this.pnlSeferUst.SuspendLayout();
            this.tabGunlukRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukOzet)).BeginInit();
            this.pnlGunlukAlt.SuspendLayout();
            this.pnlGunlukUst.SuspendLayout();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(980, 56);
            this.pnlUst.TabIndex = 0;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(18, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Doluluk, Gelir ve Günlük Satış Raporları";

            // tabRaporlar
            this.tabRaporlar.Controls.Add(this.tabSeferRaporu);
            this.tabRaporlar.Controls.Add(this.tabGunlukRapor);
            this.tabRaporlar.Dock = DockStyle.Fill;
            this.tabRaporlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tabRaporlar.Location = new Point(0, 56);
            this.tabRaporlar.Name = "tabRaporlar";
            this.tabRaporlar.SelectedIndex = 0;
            this.tabRaporlar.Size = new Size(980, 504);
            this.tabRaporlar.TabIndex = 1;

            // === TAB 1: Sefer Bazlı Doluluk ve Gelir ===
            this.tabSeferRaporu.BackColor = Color.White;
            this.tabSeferRaporu.Name = "tabSeferRaporu";
            this.tabSeferRaporu.Padding = new Padding(6);
            this.tabSeferRaporu.Text = "Sefer Doluluk ve Gelir Raporu";

            // pnlSeferUst
            this.pnlSeferUst.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlSeferUst.Controls.Add(this.btnSeferRaporYenile);
            this.pnlSeferUst.Controls.Add(this.lblSeferAciklama);
            this.pnlSeferUst.Dock = DockStyle.Top;
            this.pnlSeferUst.Height = 48;
            this.pnlSeferUst.Name = "pnlSeferUst";

            this.lblSeferAciklama.AutoSize = true;
            this.lblSeferAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblSeferAciklama.Location = new Point(12, 14);
            this.lblSeferAciklama.Name = "lblSeferAciklama";
            this.lblSeferAciklama.Text = "Aktif biletlerden (iptaller hariç) hesaplanan sefer bazlı doluluk ve net gelir tablosu.";

            this.btnSeferRaporYenile.BackColor = Color.RoyalBlue;
            this.btnSeferRaporYenile.FlatStyle = FlatStyle.Flat;
            this.btnSeferRaporYenile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSeferRaporYenile.ForeColor = Color.White;
            this.btnSeferRaporYenile.Location = new Point(790, 8);
            this.btnSeferRaporYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSeferRaporYenile.Name = "btnSeferRaporYenile";
            this.btnSeferRaporYenile.Size = new Size(155, 32);
            this.btnSeferRaporYenile.Text = "Raporu Yenile";
            this.btnSeferRaporYenile.UseVisualStyleBackColor = false;
            this.btnSeferRaporYenile.Click += new EventHandler(this.btnSeferRaporYenile_Click);

            // pnlSeferAlt
            this.pnlSeferAlt.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlSeferAlt.Controls.Add(this.lblSeferOzet);
            this.pnlSeferAlt.Dock = DockStyle.Bottom;
            this.pnlSeferAlt.Height = 46;
            this.pnlSeferAlt.Name = "pnlSeferAlt";

            this.lblSeferOzet.AutoSize = true;
            this.lblSeferOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblSeferOzet.ForeColor = Color.FromArgb(20, 33, 61);
            this.lblSeferOzet.Location = new Point(12, 13);
            this.lblSeferOzet.Name = "lblSeferOzet";
            this.lblSeferOzet.Text = "Toplam Özet: Hesaplanıyor...";

            // dgvSeferRapor
            this.dgvSeferRapor.AllowUserToAddRows = false;
            this.dgvSeferRapor.AllowUserToDeleteRows = false;
            this.dgvSeferRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeferRapor.BackgroundColor = Color.White;
            this.dgvSeferRapor.ColumnHeadersHeight = 34;
            this.dgvSeferRapor.Dock = DockStyle.Fill;
            this.dgvSeferRapor.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.dgvSeferRapor.MultiSelect = false;
            this.dgvSeferRapor.Name = "dgvSeferRapor";
            this.dgvSeferRapor.ReadOnly = true;
            this.dgvSeferRapor.RowHeadersVisible = false;
            this.dgvSeferRapor.RowTemplate.Height = 28;
            this.dgvSeferRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.tabSeferRaporu.Controls.Add(this.dgvSeferRapor);
            this.tabSeferRaporu.Controls.Add(this.pnlSeferAlt);
            this.tabSeferRaporu.Controls.Add(this.pnlSeferUst);

            // === TAB 2: Günlük Satış Raporu ===
            this.tabGunlukRapor.BackColor = Color.White;
            this.tabGunlukRapor.Name = "tabGunlukRapor";
            this.tabGunlukRapor.Padding = new Padding(6);
            this.tabGunlukRapor.Text = "Günlük Satış Raporu";

            // pnlGunlukUst
            this.pnlGunlukUst.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlGunlukUst.Controls.Add(this.btnTumGunler);
            this.pnlGunlukUst.Controls.Add(this.btnGunlukGetir);
            this.pnlGunlukUst.Controls.Add(this.dtpGun);
            this.pnlGunlukUst.Controls.Add(this.lblTarih);
            this.pnlGunlukUst.Dock = DockStyle.Top;
            this.pnlGunlukUst.Height = 50;
            this.pnlGunlukUst.Name = "pnlGunlukUst";

            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTarih.Location = new Point(12, 15);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Text = "Satış Tarihi:";

            this.dtpGun.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.dtpGun.Format = DateTimePickerFormat.Short;
            this.dtpGun.Location = new Point(110, 12);
            this.dtpGun.Name = "dtpGun";
            this.dtpGun.Size = new Size(150, 24);

            this.btnGunlukGetir.BackColor = Color.SeaGreen;
            this.btnGunlukGetir.FlatStyle = FlatStyle.Flat;
            this.btnGunlukGetir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnGunlukGetir.ForeColor = Color.White;
            this.btnGunlukGetir.Location = new Point(275, 9);
            this.btnGunlukGetir.Name = "btnGunlukGetir";
            this.btnGunlukGetir.Size = new Size(165, 32);
            this.btnGunlukGetir.Text = "Seçili Günü Getir";
            this.btnGunlukGetir.UseVisualStyleBackColor = false;
            this.btnGunlukGetir.Click += new EventHandler(this.btnGunlukGetir_Click);

            this.btnTumGunler.BackColor = Color.SlateGray;
            this.btnTumGunler.FlatStyle = FlatStyle.Flat;
            this.btnTumGunler.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTumGunler.ForeColor = Color.White;
            this.btnTumGunler.Location = new Point(450, 9);
            this.btnTumGunler.Name = "btnTumGunler";
            this.btnTumGunler.Size = new Size(175, 32);
            this.btnTumGunler.Text = "Tüm Günleri Göster";
            this.btnTumGunler.UseVisualStyleBackColor = false;
            this.btnTumGunler.Click += new EventHandler(this.btnTumGunler_Click);

            // dgvGunlukOzet
            this.dgvGunlukOzet.AllowUserToAddRows = false;
            this.dgvGunlukOzet.AllowUserToDeleteRows = false;
            this.dgvGunlukOzet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGunlukOzet.BackgroundColor = Color.White;
            this.dgvGunlukOzet.ColumnHeadersHeight = 32;
            this.dgvGunlukOzet.Dock = DockStyle.Top;
            this.dgvGunlukOzet.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.dgvGunlukOzet.Height = 145;
            this.dgvGunlukOzet.MultiSelect = false;
            this.dgvGunlukOzet.Name = "dgvGunlukOzet";
            this.dgvGunlukOzet.ReadOnly = true;
            this.dgvGunlukOzet.RowHeadersVisible = false;
            this.dgvGunlukOzet.RowTemplate.Height = 26;
            this.dgvGunlukOzet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // lblDetayBaslik
            this.lblDetayBaslik.BackColor = Color.FromArgb(226, 232, 240);
            this.lblDetayBaslik.Dock = DockStyle.Top;
            this.lblDetayBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDetayBaslik.ForeColor = Color.FromArgb(20, 33, 61);
            this.lblDetayBaslik.Height = 28;
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Padding = new Padding(8, 5, 0, 0);
            this.lblDetayBaslik.Text = "Satış Detay Kayıtları";

            // dgvGunlukDetay
            this.dgvGunlukDetay.AllowUserToAddRows = false;
            this.dgvGunlukDetay.AllowUserToDeleteRows = false;
            this.dgvGunlukDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGunlukDetay.BackgroundColor = Color.White;
            this.dgvGunlukDetay.ColumnHeadersHeight = 32;
            this.dgvGunlukDetay.Dock = DockStyle.Fill;
            this.dgvGunlukDetay.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.dgvGunlukDetay.MultiSelect = false;
            this.dgvGunlukDetay.Name = "dgvGunlukDetay";
            this.dgvGunlukDetay.ReadOnly = true;
            this.dgvGunlukDetay.RowHeadersVisible = false;
            this.dgvGunlukDetay.RowTemplate.Height = 26;
            this.dgvGunlukDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // pnlGunlukAlt
            this.pnlGunlukAlt.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlGunlukAlt.Controls.Add(this.lblGunlukOzet);
            this.pnlGunlukAlt.Dock = DockStyle.Bottom;
            this.pnlGunlukAlt.Height = 46;
            this.pnlGunlukAlt.Name = "pnlGunlukAlt";

            this.lblGunlukOzet.AutoSize = true;
            this.lblGunlukOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGunlukOzet.ForeColor = Color.FromArgb(20, 33, 61);
            this.lblGunlukOzet.Location = new Point(12, 13);
            this.lblGunlukOzet.Name = "lblGunlukOzet";
            this.lblGunlukOzet.Text = "Günlük Özet: Hesaplanıyor...";

            this.tabGunlukRapor.Controls.Add(this.dgvGunlukDetay);
            this.tabGunlukRapor.Controls.Add(this.lblDetayBaslik);
            this.tabGunlukRapor.Controls.Add(this.dgvGunlukOzet);
            this.tabGunlukRapor.Controls.Add(this.pnlGunlukAlt);
            this.tabGunlukRapor.Controls.Add(this.pnlGunlukUst);

            // RaporlarForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(980, 560);
            this.Controls.Add(this.tabRaporlar);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(860, 480);
            this.Name = "RaporlarForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Raporlar";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.tabRaporlar.ResumeLayout(false);
            this.tabSeferRaporu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferRapor)).EndInit();
            this.pnlSeferAlt.ResumeLayout(false);
            this.pnlSeferAlt.PerformLayout();
            this.pnlSeferUst.ResumeLayout(false);
            this.pnlSeferUst.PerformLayout();
            this.tabGunlukRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukOzet)).EndInit();
            this.pnlGunlukAlt.ResumeLayout(false);
            this.pnlGunlukAlt.PerformLayout();
            this.pnlGunlukUst.ResumeLayout(false);
            this.pnlGunlukUst.PerformLayout();
            this.ResumeLayout(false);
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private TabControl tabRaporlar;
        private TabPage tabSeferRaporu;
        private Panel pnlSeferUst;
        private Label lblSeferAciklama;
        private Button btnSeferRaporYenile;
        private DataGridView dgvSeferRapor;
        private Panel pnlSeferAlt;
        private Label lblSeferOzet;
        private TabPage tabGunlukRapor;
        private Panel pnlGunlukUst;
        private Label lblTarih;
        private DateTimePicker dtpGun;
        private Button btnGunlukGetir;
        private Button btnTumGunler;
        private DataGridView dgvGunlukOzet;
        private Label lblDetayBaslik;
        private DataGridView dgvGunlukDetay;
        private Panel pnlGunlukAlt;
        private Label lblGunlukOzet;
    }
}

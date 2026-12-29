using System;
using System.Drawing;
using System.Windows.Forms;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    partial class BiletIptalForm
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
            this.txtAra = new TextBox();
            this.lblAra = new Label();
            this.dgvBiletler = new DataGridView();
            this.pnlAlt = new Panel();
            this.btnLogGoster = new Button();
            this.btnBiletIptal = new Button();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBiletler)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.BackColor = Color.FromArgb(30, 41, 59);
            this.pnlUst.Controls.Add(this.txtAra);
            this.pnlUst.Controls.Add(this.lblAra);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(880, 60);
            this.pnlUst.TabIndex = 0;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(18, 17);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Aktif Biletler ve Bilet İptal İşlemleri";

            // lblAra
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblAra.ForeColor = Color.White;
            this.lblAra.Location = new Point(545, 21);
            this.lblAra.Name = "lblAra";
            this.lblAra.Text = "TC / Yolcu Ara:";

            // txtAra
            this.txtAra.Font = new Font("Segoe UI", 9.5F);
            this.txtAra.Location = new Point(655, 18);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new Size(205, 24);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new EventHandler(this.txtAra_TextChanged);

            // dgvBiletler
            this.dgvBiletler.AllowUserToAddRows = false;
            this.dgvBiletler.AllowUserToDeleteRows = false;
            this.dgvBiletler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBiletler.BackgroundColor = Color.White;
            this.dgvBiletler.ColumnHeadersHeight = 34;
            this.dgvBiletler.Dock = DockStyle.Fill;
            this.dgvBiletler.Location = new Point(0, 60);
            this.dgvBiletler.MultiSelect = false;
            this.dgvBiletler.Name = "dgvBiletler";
            this.dgvBiletler.ReadOnly = true;
            this.dgvBiletler.RowHeadersVisible = false;
            this.dgvBiletler.RowTemplate.Height = 28;
            this.dgvBiletler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBiletler.Size = new Size(880, 355);
            this.dgvBiletler.TabIndex = 2;

            // pnlAlt
            this.pnlAlt.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlAlt.Controls.Add(this.btnLogGoster);
            this.pnlAlt.Controls.Add(this.btnBiletIptal);
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Location = new Point(0, 415);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new Size(880, 60);
            this.pnlAlt.TabIndex = 3;

            // btnLogGoster
            this.btnLogGoster.BackColor = Color.SlateGray;
            this.btnLogGoster.FlatStyle = FlatStyle.Flat;
            this.btnLogGoster.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLogGoster.ForeColor = Color.White;
            this.btnLogGoster.Location = new Point(18, 12);
            this.btnLogGoster.Name = "btnLogGoster";
            this.btnLogGoster.Size = new Size(185, 36);
            this.btnLogGoster.TabIndex = 0;
            this.btnLogGoster.Text = "İptal Loglarını Görüntüle";
            this.btnLogGoster.UseVisualStyleBackColor = false;
            this.btnLogGoster.Click += new EventHandler(this.btnLogGoster_Click);

            // btnBiletIptal
            this.btnBiletIptal.BackColor = Color.Crimson;
            this.btnBiletIptal.FlatStyle = FlatStyle.Flat;
            this.btnBiletIptal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnBiletIptal.ForeColor = Color.White;
            this.btnBiletIptal.Location = new Point(660, 12);
            this.btnBiletIptal.Name = "btnBiletIptal";
            this.btnBiletIptal.Size = new Size(200, 36);
            this.btnBiletIptal.TabIndex = 1;
            this.btnBiletIptal.Text = "Seçili Bileti İptal Et";
            this.btnBiletIptal.UseVisualStyleBackColor = false;
            this.btnBiletIptal.Click += new EventHandler(this.btnBiletIptal_Click);

            // BiletIptalForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(880, 475);
            this.Controls.Add(this.dgvBiletler);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BiletIptalForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Bilet İptal Ekranı";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBiletler)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAra;
        private TextBox txtAra;
        private DataGridView dgvBiletler;
        private Panel pnlAlt;
        private Button btnLogGoster;
        private Button btnBiletIptal;
    }
}

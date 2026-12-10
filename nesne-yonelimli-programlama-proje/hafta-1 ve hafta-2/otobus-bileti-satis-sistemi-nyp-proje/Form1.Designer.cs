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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnSeferGuncelle = new System.Windows.Forms.Button();
            this.btnSeferEkle = new System.Windows.Forms.Button();
            this.dgvSeferler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).BeginInit();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlUst.Controls.Add(this.btnSeferGuncelle);
            this.pnlUst.Controls.Add(this.btnSeferEkle);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(900, 65);
            this.pnlUst.TabIndex = 0;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(277, 32);
            this.lblBaslik.Text = "Otobüs Bileti Satış Sistemi";

            this.btnSeferEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSeferEkle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSeferEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeferEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSeferEkle.ForeColor = System.Drawing.Color.White;
            this.btnSeferEkle.Location = new System.Drawing.Point(565, 15);
            this.btnSeferEkle.Name = "btnSeferEkle";
            this.btnSeferEkle.Size = new System.Drawing.Size(145, 35);
            this.btnSeferEkle.TabIndex = 1;
            this.btnSeferEkle.Text = "+ Yeni Sefer Ekle";
            this.btnSeferEkle.UseVisualStyleBackColor = false;
            this.btnSeferEkle.Click += new System.EventHandler(this.btnSeferEkle_Click);

            this.btnSeferGuncelle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSeferGuncelle.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSeferGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeferGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSeferGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnSeferGuncelle.Location = new System.Drawing.Point(720, 15);
            this.btnSeferGuncelle.Name = "btnSeferGuncelle";
            this.btnSeferGuncelle.Size = new System.Drawing.Size(160, 35);
            this.btnSeferGuncelle.TabIndex = 2;
            this.btnSeferGuncelle.Text = "Seçili Seferi Güncelle";
            this.btnSeferGuncelle.UseVisualStyleBackColor = false;
            this.btnSeferGuncelle.Click += new System.EventHandler(this.btnSeferGuncelle_Click);

            this.dgvSeferler.AllowUserToAddRows = false;
            this.dgvSeferler.AllowUserToDeleteRows = false;
            this.dgvSeferler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeferler.BackgroundColor = System.Drawing.Color.White;
            this.dgvSeferler.ColumnHeadersHeight = 35;
            this.dgvSeferler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSeferler.Location = new System.Drawing.Point(0, 65);
            this.dgvSeferler.MultiSelect = false;
            this.dgvSeferler.Name = "dgvSeferler";
            this.dgvSeferler.ReadOnly = true;
            this.dgvSeferler.RowHeadersVisible = false;
            this.dgvSeferler.RowTemplate.Height = 30;
            this.dgvSeferler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeferler.Size = new System.Drawing.Size(900, 435);
            this.dgvSeferler.TabIndex = 1;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvSeferler);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Otobüs Bileti Satış Otomasyonu";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeferler)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnSeferEkle;
        private System.Windows.Forms.Button btnSeferGuncelle;
        private System.Windows.Forms.DataGridView dgvSeferler;
    }
}

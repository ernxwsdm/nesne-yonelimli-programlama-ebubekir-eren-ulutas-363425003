namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    partial class SeferIslemForm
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
            this.lblOtobus = new System.Windows.Forms.Label();
            this.cmbOtobus = new System.Windows.Forms.ComboBox();
            this.lblKalkis = new System.Windows.Forms.Label();
            this.txtKalkis = new System.Windows.Forms.TextBox();
            this.lblVaris = new System.Windows.Forms.Label();
            this.txtVaris = new System.Windows.Forms.TextBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpTarihSaat = new System.Windows.Forms.DateTimePicker();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblOtobus.AutoSize = true;
            this.lblOtobus.Location = new System.Drawing.Point(25, 25);
            this.lblOtobus.Name = "lblOtobus";
            this.lblOtobus.Size = new System.Drawing.Size(52, 16);
            this.lblOtobus.Text = "Otobüs:";

            this.cmbOtobus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOtobus.Location = new System.Drawing.Point(130, 22);
            this.cmbOtobus.Name = "cmbOtobus";
            this.cmbOtobus.Size = new System.Drawing.Size(220, 24);
            this.cmbOtobus.TabIndex = 0;

            this.lblKalkis.AutoSize = true;
            this.lblKalkis.Location = new System.Drawing.Point(25, 65);
            this.lblKalkis.Name = "lblKalkis";
            this.lblKalkis.Size = new System.Drawing.Size(75, 16);
            this.lblKalkis.Text = "Kalkış Yeri:";

            this.txtKalkis.Location = new System.Drawing.Point(130, 62);
            this.txtKalkis.Name = "txtKalkis";
            this.txtKalkis.Size = new System.Drawing.Size(220, 22);
            this.txtKalkis.TabIndex = 1;

            this.lblVaris.AutoSize = true;
            this.lblVaris.Location = new System.Drawing.Point(25, 105);
            this.lblVaris.Name = "lblVaris";
            this.lblVaris.Size = new System.Drawing.Size(70, 16);
            this.lblVaris.Text = "Varış Yeri:";

            this.txtVaris.Location = new System.Drawing.Point(130, 102);
            this.txtVaris.Name = "txtVaris";
            this.txtVaris.Size = new System.Drawing.Size(220, 22);
            this.txtVaris.TabIndex = 2;

            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(25, 145);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(76, 16);
            this.lblTarih.Text = "Tarih / Saat:";

            this.dtpTarihSaat.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpTarihSaat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTarihSaat.Location = new System.Drawing.Point(130, 142);
            this.dtpTarihSaat.Name = "dtpTarihSaat";
            this.dtpTarihSaat.Size = new System.Drawing.Size(220, 22);
            this.dtpTarihSaat.TabIndex = 3;

            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Location = new System.Drawing.Point(25, 185);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(81, 16);
            this.lblFiyat.Text = "Bilet Fiyatı (₺):";

            this.txtFiyat.Location = new System.Drawing.Point(130, 182);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(220, 22);
            this.txtFiyat.TabIndex = 4;

            this.btnKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(130, 225);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(220, 36);
            this.btnKaydet.TabIndex = 5;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 290);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.dtpTarihSaat);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.txtVaris);
            this.Controls.Add(this.lblVaris);
            this.Controls.Add(this.txtKalkis);
            this.Controls.Add(this.lblKalkis);
            this.Controls.Add(this.cmbOtobus);
            this.Controls.Add(this.lblOtobus);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SeferIslemForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sefer İşlemi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOtobus;
        private System.Windows.Forms.ComboBox cmbOtobus;
        private System.Windows.Forms.Label lblKalkis;
        private System.Windows.Forms.TextBox txtKalkis;
        private System.Windows.Forms.Label lblVaris;
        private System.Windows.Forms.TextBox txtVaris;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarihSaat;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Button btnKaydet;
    }
}

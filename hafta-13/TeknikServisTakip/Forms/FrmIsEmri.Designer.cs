namespace TeknikServisTakip.Forms
{
    partial class FrmIsEmri
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblMusteri, lblPersonel, lblCihazTuru, lblMarka, lblModel, lblSeriNo, lblEk1, lblEk2, lblAriza, lblUcret, lblDurum;
        private System.Windows.Forms.ComboBox cmbMusteri, cmbPersonel, cmbCihazTuru, cmbDurum;
        private System.Windows.Forms.TextBox txtMarka, txtModel, txtSeriNo, txtEk1, txtEk2, txtAriza, txtUcret;
        private System.Windows.Forms.Button btnKaydet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblMusteri = new System.Windows.Forms.Label { Text = "Müşteri:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            this.cmbMusteri = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 17), Size = new System.Drawing.Size(220, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            this.lblPersonel = new System.Windows.Forms.Label { Text = "Personel:", Location = new System.Drawing.Point(20, 55), AutoSize = true };
            this.cmbPersonel = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 52), Size = new System.Drawing.Size(220, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            this.lblCihazTuru = new System.Windows.Forms.Label { Text = "Cihaz Türü:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            this.cmbCihazTuru = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 87), Size = new System.Drawing.Size(220, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
            this.cmbCihazTuru.SelectedIndexChanged += new System.EventHandler(this.cmbCihazTuru_SelectedIndexChanged);

            this.lblMarka = new System.Windows.Forms.Label { Text = "Marka:", Location = new System.Drawing.Point(20, 125), AutoSize = true };
            this.txtMarka = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 122), Size = new System.Drawing.Size(220, 23) };

            this.lblModel = new System.Windows.Forms.Label { Text = "Model:", Location = new System.Drawing.Point(20, 160), AutoSize = true };
            this.txtModel = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 157), Size = new System.Drawing.Size(220, 23) };

            this.lblSeriNo = new System.Windows.Forms.Label { Text = "Seri No:", Location = new System.Drawing.Point(20, 195), AutoSize = true };
            this.txtSeriNo = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 192), Size = new System.Drawing.Size(220, 23) };

            this.lblEk1 = new System.Windows.Forms.Label { Text = "RAM:", Location = new System.Drawing.Point(20, 230), AutoSize = true };
            this.txtEk1 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 227), Size = new System.Drawing.Size(220, 23) };

            this.lblEk2 = new System.Windows.Forms.Label { Text = "İşlemci:", Location = new System.Drawing.Point(20, 265), AutoSize = true };
            this.txtEk2 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 262), Size = new System.Drawing.Size(220, 23) };

            this.lblAriza = new System.Windows.Forms.Label { Text = "Arıza Açıklaması:", Location = new System.Drawing.Point(20, 300), AutoSize = true };
            this.txtAriza = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 297), Size = new System.Drawing.Size(220, 60), Multiline = true };

            this.lblUcret = new System.Windows.Forms.Label { Text = "Tahmini Ücret:", Location = new System.Drawing.Point(20, 370), AutoSize = true };
            this.txtUcret = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(160, 367), Size = new System.Drawing.Size(220, 23) };

            this.lblDurum = new System.Windows.Forms.Label { Text = "Durum:", Location = new System.Drawing.Point(20, 405), AutoSize = true };
            this.cmbDurum = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 402), Size = new System.Drawing.Size(220, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            this.btnKaydet = new System.Windows.Forms.Button { Text = "İş Emri Oluştur", Location = new System.Drawing.Point(160, 440), Size = new System.Drawing.Size(220, 35) };
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.ClientSize = new System.Drawing.Size(420, 500);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMusteri, this.cmbMusteri, this.lblPersonel, this.cmbPersonel,
                this.lblCihazTuru, this.cmbCihazTuru, this.lblMarka, this.txtMarka,
                this.lblModel, this.txtModel, this.lblSeriNo, this.txtSeriNo,
                this.lblEk1, this.txtEk1, this.lblEk2, this.txtEk2,
                this.lblAriza, this.txtAriza, this.lblUcret, this.txtUcret,
                this.lblDurum, this.cmbDurum, this.btnKaydet
            });
            this.Text = "Cihaz ve İş Emri Oluşturma";
            this.Load += new System.EventHandler(this.FrmIsEmri_Load);
        }
    }
}

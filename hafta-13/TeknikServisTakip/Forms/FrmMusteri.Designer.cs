namespace TeknikServisTakip.Forms
{
    partial class FrmMusteri
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DataGridView dgvMusteriler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.SuspendLayout();

            this.lblAdSoyad.Location = new System.Drawing.Point(20, 20);
            this.lblAdSoyad.Text = "Ad Soyad:";
            this.txtAdSoyad.Location = new System.Drawing.Point(120, 17);
            this.txtAdSoyad.Size = new System.Drawing.Size(200, 23);

            this.lblTelefon.Location = new System.Drawing.Point(20, 55);
            this.lblTelefon.Text = "Telefon:";
            this.txtTelefon.Location = new System.Drawing.Point(120, 52);
            this.txtTelefon.Size = new System.Drawing.Size(200, 23);

            this.lblEposta.Location = new System.Drawing.Point(20, 90);
            this.lblEposta.Text = "E-posta:";
            this.txtEposta.Location = new System.Drawing.Point(120, 87);
            this.txtEposta.Size = new System.Drawing.Size(200, 23);

            this.lblAdres.Location = new System.Drawing.Point(20, 125);
            this.lblAdres.Text = "Adres:";
            this.txtAdres.Location = new System.Drawing.Point(120, 122);
            this.txtAdres.Size = new System.Drawing.Size(200, 23);

            this.btnKaydet.Location = new System.Drawing.Point(120, 160);
            this.btnKaydet.Size = new System.Drawing.Size(200, 32);
            this.btnKaydet.Text = "Müşteri Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.dgvMusteriler.Location = new System.Drawing.Point(20, 210);
            this.dgvMusteriler.Size = new System.Drawing.Size(640, 220);
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.ReadOnly = true;

            this.ClientSize = new System.Drawing.Size(684, 451);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAdSoyad, this.txtAdSoyad, this.lblTelefon, this.txtTelefon,
                this.lblEposta, this.txtEposta, this.lblAdres, this.txtAdres,
                this.btnKaydet, this.dgvMusteriler
            });
            this.Text = "Müşteri Yönetimi";
            this.Load += new System.EventHandler(this.FrmMusteri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

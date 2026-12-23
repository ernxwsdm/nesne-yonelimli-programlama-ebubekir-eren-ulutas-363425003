namespace TeknikServisTakip.Forms
{
    partial class FrmTakip
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbDurumFiltre, cmbYeniDurum;
        private System.Windows.Forms.TextBox txtArama, txtYapilanIslem;
        private System.Windows.Forms.Button btnYenile, btnGuncelle, btnMusteriAc, btnIsEmriAc;
        private System.Windows.Forms.DataGridView dgvIsEmirleri;
        private System.Windows.Forms.Label lblDashboard, lblDurumFiltre, lblArama, lblYeniDurum, lblYapilan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvIsEmirleri = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsEmirleri)).BeginInit();

            this.btnMusteriAc = new System.Windows.Forms.Button { Text = "Müşteri Yönetimi", Location = new System.Drawing.Point(20, 15), Size = new System.Drawing.Size(140, 32) };
            this.btnMusteriAc.Click += new System.EventHandler(this.btnMusteriAc_Click);

            this.btnIsEmriAc = new System.Windows.Forms.Button { Text = "Yeni İş Emri", Location = new System.Drawing.Point(170, 15), Size = new System.Drawing.Size(140, 32) };
            this.btnIsEmriAc.Click += new System.EventHandler(this.btnIsEmriAc_Click);

            this.lblDurumFiltre = new System.Windows.Forms.Label { Text = "Durum:", Location = new System.Drawing.Point(340, 22), AutoSize = true };
            this.cmbDurumFiltre = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(390, 19), Size = new System.Drawing.Size(130, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
            this.cmbDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbDurumFiltre_SelectedIndexChanged);

            this.lblArama = new System.Windows.Forms.Label { Text = "Ara (Ad/SeriNo):", Location = new System.Drawing.Point(540, 22), AutoSize = true };
            this.txtArama = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(640, 19), Size = new System.Drawing.Size(150, 23) };
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);

            this.btnYenile = new System.Windows.Forms.Button { Text = "Yenile", Location = new System.Drawing.Point(805, 17), Size = new System.Drawing.Size(80, 27) };
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.dgvIsEmirleri.Location = new System.Drawing.Point(20, 60);
            this.dgvIsEmirleri.Size = new System.Drawing.Size(865, 300);
            this.dgvIsEmirleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIsEmirleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIsEmirleri.ReadOnly = true;
            this.dgvIsEmirleri.SelectionChanged += new System.EventHandler(this.dgvIsEmirleri_SelectionChanged);

            this.lblYeniDurum = new System.Windows.Forms.Label { Text = "Yeni Durum:", Location = new System.Drawing.Point(20, 380), AutoSize = true };
            this.cmbYeniDurum = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(100, 377), Size = new System.Drawing.Size(150, 23), DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            this.lblYapilan = new System.Windows.Forms.Label { Text = "Yapılan İşlem:", Location = new System.Drawing.Point(270, 380), AutoSize = true };
            this.txtYapilanIslem = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(360, 377), Size = new System.Drawing.Size(380, 23) };

            this.btnGuncelle = new System.Windows.Forms.Button { Text = "Durum Güncelle", Location = new System.Drawing.Point(755, 375), Size = new System.Drawing.Size(130, 28) };
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.lblDashboard = new System.Windows.Forms.Label { Text = "Toplam: 0", Location = new System.Drawing.Point(20, 420), AutoSize = true };

            this.ClientSize = new System.Drawing.Size(905, 455);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnMusteriAc, this.btnIsEmriAc, this.lblDurumFiltre, this.cmbDurumFiltre,
                this.lblArama, this.txtArama, this.btnYenile, this.dgvIsEmirleri,
                this.lblYeniDurum, this.cmbYeniDurum, this.lblYapilan, this.txtYapilanIslem,
                this.btnGuncelle, this.lblDashboard
            });
            this.Text = "Akıllı Teknik Servis - İş Emri Takip";
            this.Load += new System.EventHandler(this.FrmTakip_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsEmirleri)).EndInit();
        }
    }
}

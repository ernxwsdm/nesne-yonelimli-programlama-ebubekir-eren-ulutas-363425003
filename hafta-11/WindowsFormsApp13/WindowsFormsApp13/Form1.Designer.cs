using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpAracEkle;
        private Label lblMarka, lblModel, lblRenk, lblUretimYili, lblGunlukUcret, lblKapiSayisi, lblYakitTuru, lblVitesTuru;
        private TextBox txtMarka, txtModel, txtRenk, txtGunlukUcret;
        private NumericUpDown nudUretimYili, nudKapiSayisi;
        private ComboBox cmbYakitTuru, cmbVitesTuru;
        private Button btnAracEkle;
        private Label lblSeciliAracId;

        private GroupBox grpKiralama;
        private Label lblSecilenAracId, lblMusteri, lblTelefon, lblBaslangic, lblGunSayisi, lblToplamBaslik, lblToplamUcret, lblSeciliAracBilgi;
        private TextBox txtSecilenAracId, txtMusteri, txtTelefon;
        private DateTimePicker dtpBaslangic;
        private NumericUpDown nudGunSayisi;
        private Button btnHesapla, btnKirala, btnTeslimAl, btnAracSil;

        private GroupBox grpAraclar;
        private TextBox txtAra;
        private Button btnAra;
        private CheckBox chkSadeceMusait;
        private Label lblGunlukGelir;
        private DataGridView dgvAraclar;

        private GroupBox grpKiralamalar;
        private DataGridView dgvKiralamalar;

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
            this.grpAracEkle = new GroupBox();
            this.lblMarka = new Label();
            this.txtMarka = new TextBox();
            this.lblModel = new Label();
            this.txtModel = new TextBox();
            this.lblRenk = new Label();
            this.txtRenk = new TextBox();
            this.lblUretimYili = new Label();
            this.nudUretimYili = new NumericUpDown();
            this.lblGunlukUcret = new Label();
            this.txtGunlukUcret = new TextBox();
            this.lblKapiSayisi = new Label();
            this.nudKapiSayisi = new NumericUpDown();
            this.lblYakitTuru = new Label();
            this.cmbYakitTuru = new ComboBox();
            this.lblVitesTuru = new Label();
            this.cmbVitesTuru = new ComboBox();
            this.btnAracEkle = new Button();

            this.grpKiralama = new GroupBox();
            this.lblSeciliAracBilgi = new Label();
            this.lblSecilenAracId = new Label();
            this.txtSecilenAracId = new TextBox();
            this.lblMusteri = new Label();
            this.txtMusteri = new TextBox();
            this.lblTelefon = new Label();
            this.txtTelefon = new TextBox();
            this.lblBaslangic = new Label();
            this.dtpBaslangic = new DateTimePicker();
            this.lblGunSayisi = new Label();
            this.nudGunSayisi = new NumericUpDown();
            this.lblToplamBaslik = new Label();
            this.lblToplamUcret = new Label();
            this.btnHesapla = new Button();
            this.btnKirala = new Button();
            this.btnTeslimAl = new Button();
            this.btnAracSil = new Button();
            this.lblSeciliAracId = new Label();

            this.grpAraclar = new GroupBox();
            this.txtAra = new TextBox();
            this.btnAra = new Button();
            this.chkSadeceMusait = new CheckBox();
            this.lblGunlukGelir = new Label();
            this.dgvAraclar = new DataGridView();

            this.grpKiralamalar = new GroupBox();
            this.dgvKiralamalar = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.SuspendLayout();

            this.grpAracEkle.Text = "Araç Ekleme";
            this.grpAracEkle.Location = new Point(12, 12);
            this.grpAracEkle.Size = new Size(440, 290);

            this.lblMarka.Text = "Marka:";
            this.lblMarka.Location = new Point(15, 28);
            this.lblMarka.AutoSize = true;
            this.txtMarka.Location = new Point(125, 25);
            this.txtMarka.Size = new Size(280, 23);

            this.lblModel.Text = "Model:";
            this.lblModel.Location = new Point(15, 58);
            this.lblModel.AutoSize = true;
            this.txtModel.Location = new Point(125, 55);
            this.txtModel.Size = new Size(280, 23);

            this.lblRenk.Text = "Renk:";
            this.lblRenk.Location = new Point(15, 88);
            this.lblRenk.AutoSize = true;
            this.txtRenk.Location = new Point(125, 85);
            this.txtRenk.Size = new Size(280, 23);

            this.lblUretimYili.Text = "Üretim Yılı:";
            this.lblUretimYili.Location = new Point(15, 118);
            this.lblUretimYili.AutoSize = true;
            this.nudUretimYili.Location = new Point(125, 115);
            this.nudUretimYili.Size = new Size(120, 23);

            this.lblGunlukUcret.Text = "Günlük Ücret:";
            this.lblGunlukUcret.Location = new Point(15, 148);
            this.lblGunlukUcret.AutoSize = true;
            this.txtGunlukUcret.Location = new Point(125, 145);
            this.txtGunlukUcret.Size = new Size(120, 23);

            this.lblKapiSayisi.Text = "Kapı Sayısı:";
            this.lblKapiSayisi.Location = new Point(15, 178);
            this.lblKapiSayisi.AutoSize = true;
            this.nudKapiSayisi.Location = new Point(125, 175);
            this.nudKapiSayisi.Size = new Size(120, 23);

            this.lblYakitTuru.Text = "Yakıt Türü:";
            this.lblYakitTuru.Location = new Point(15, 208);
            this.lblYakitTuru.AutoSize = true;
            this.cmbYakitTuru.Location = new Point(125, 205);
            this.cmbYakitTuru.Size = new Size(160, 23);
            this.cmbYakitTuru.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblVitesTuru.Text = "Vites Türü:";
            this.lblVitesTuru.Location = new Point(15, 238);
            this.lblVitesTuru.AutoSize = true;
            this.cmbVitesTuru.Location = new Point(125, 235);
            this.cmbVitesTuru.Size = new Size(160, 23);
            this.cmbVitesTuru.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnAracEkle.Text = "Araç Ekle";
            this.btnAracEkle.Location = new Point(300, 235);
            this.btnAracEkle.Size = new Size(105, 32);
            this.btnAracEkle.Click += new EventHandler(this.btnAracEkle_Click);

            this.grpAracEkle.Controls.AddRange(new Control[] {
                lblMarka, txtMarka, lblModel, txtModel, lblRenk, txtRenk,
                lblUretimYili, nudUretimYili, lblGunlukUcret, txtGunlukUcret,
                lblKapiSayisi, nudKapiSayisi, lblYakitTuru, cmbYakitTuru,
                lblVitesTuru, cmbVitesTuru, btnAracEkle
            });

            this.grpKiralama.Text = "Kiralama İşlemleri";
            this.grpKiralama.Location = new Point(465, 12);
            this.grpKiralama.Size = new Size(550, 290);

            this.lblSeciliAracId.Text = "Seçilen Araç ID:";
            this.lblSeciliAracId.Location = new Point(15, 28);
            this.lblSeciliAracId.AutoSize = true;
            this.txtSecilenAracId.Location = new Point(125, 25);
            this.txtSecilenAracId.Size = new Size(70, 23);
            this.txtSecilenAracId.ReadOnly = true;

            this.lblSeciliAracBilgi.Text = "Seçili Araç: Yok";
            this.lblSeciliAracBilgi.Location = new Point(205, 28);
            this.lblSeciliAracBilgi.AutoSize = true;

            this.lblMusteri.Text = "Müşteri Ad Soyad:";
            this.lblMusteri.Location = new Point(15, 62);
            this.lblMusteri.AutoSize = true;
            this.txtMusteri.Location = new Point(125, 59);
            this.txtMusteri.Size = new Size(220, 23);

            this.lblTelefon.Text = "Telefon:";
            this.lblTelefon.Location = new Point(15, 94);
            this.lblTelefon.AutoSize = true;
            this.txtTelefon.Location = new Point(125, 91);
            this.txtTelefon.Size = new Size(160, 23);

            this.lblBaslangic.Text = "Başlangıç Tarihi:";
            this.lblBaslangic.Location = new Point(15, 126);
            this.lblBaslangic.AutoSize = true;
            this.dtpBaslangic.Location = new Point(125, 123);
            this.dtpBaslangic.Size = new Size(160, 23);
            this.dtpBaslangic.Format = DateTimePickerFormat.Short;

            this.lblGunSayisi.Text = "Gün Sayısı:";
            this.lblGunSayisi.Location = new Point(15, 158);
            this.lblGunSayisi.AutoSize = true;
            this.nudGunSayisi.Location = new Point(125, 155);
            this.nudGunSayisi.Size = new Size(90, 23);

            this.lblToplamBaslik.Text = "Toplam Ücret:";
            this.lblToplamBaslik.Location = new Point(15, 192);
            this.lblToplamBaslik.AutoSize = true;
            this.lblToplamUcret.Text = "0,00 TL";
            this.lblToplamUcret.Location = new Point(125, 192);
            this.lblToplamUcret.AutoSize = true;
            this.lblToplamUcret.Font = new Font(this.Font, FontStyle.Bold);

            this.btnHesapla.Text = "Ücreti Hesapla";
            this.btnHesapla.Location = new Point(15, 230);
            this.btnHesapla.Size = new Size(115, 35);
            this.btnHesapla.Click += new EventHandler(this.btnHesapla_Click);

            this.btnKirala.Text = "Kirala";
            this.btnKirala.Location = new Point(140, 230);
            this.btnKirala.Size = new Size(100, 35);
            this.btnKirala.Click += new EventHandler(this.btnKirala_Click);

            this.btnTeslimAl.Text = "Teslim Al";
            this.btnTeslimAl.Location = new Point(250, 230);
            this.btnTeslimAl.Size = new Size(105, 35);
            this.btnTeslimAl.Click += new EventHandler(this.btnTeslimAl_Click);

            this.btnAracSil.Text = "Aracı Sil";
            this.btnAracSil.Location = new Point(365, 230);
            this.btnAracSil.Size = new Size(105, 35);
            this.btnAracSil.Click += new EventHandler(this.btnAracSil_Click);

            this.grpKiralama.Controls.AddRange(new Control[] {
                lblSecilenAracId, txtSecilenAracId, lblSeciliAracBilgi,
                lblMusteri, txtMusteri, lblTelefon, txtTelefon,
                lblBaslangic, dtpBaslangic, lblGunSayisi, nudGunSayisi,
                lblToplamBaslik, lblToplamUcret,
                btnHesapla, btnKirala, btnTeslimAl, btnAracSil
            });

            this.grpAraclar.Text = "Araçlar";
            this.grpAraclar.Location = new Point(12, 312);
            this.grpAraclar.Size = new Size(1003, 210);

            this.txtAra.Location = new Point(15, 24);
            this.txtAra.Size = new Size(200, 23);
            this.btnAra.Text = "Ara";
            this.btnAra.Location = new Point(223, 23);
            this.btnAra.Size = new Size(70, 25);
            this.btnAra.Click += new EventHandler(this.btnAra_Click);

            this.chkSadeceMusait.Text = "Sadece Müsait Araçlar";
            this.chkSadeceMusait.Location = new Point(305, 25);
            this.chkSadeceMusait.AutoSize = true;
            this.chkSadeceMusait.CheckedChanged += new EventHandler(this.chkSadeceMusait_CheckedChanged);

            this.lblGunlukGelir.Text = "Bugünkü Kiralama Geliri: 0,00 TL";
            this.lblGunlukGelir.Location = new Point(740, 27);
            this.lblGunlukGelir.AutoSize = true;
            this.lblGunlukGelir.Font = new Font(this.Font, FontStyle.Bold);

            this.dgvAraclar.Location = new Point(15, 55);
            this.dgvAraclar.Size = new Size(973, 142);
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.CellClick += new DataGridViewCellEventHandler(this.dgvAraclar_CellClick);

            this.grpAraclar.Controls.AddRange(new Control[] {
                txtAra, btnAra, chkSadeceMusait, lblGunlukGelir, dgvAraclar
            });

            this.grpKiralamalar.Text = "Kiralama Geçmişi";
            this.grpKiralamalar.Location = new Point(12, 532);
            this.grpKiralamalar.Size = new Size(1003, 190);

            this.dgvKiralamalar.Location = new Point(15, 25);
            this.dgvKiralamalar.Size = new Size(973, 152);
            this.dgvKiralamalar.ReadOnly = true;
            this.dgvKiralamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKiralamalar.MultiSelect = false;
            this.dgvKiralamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.grpKiralamalar.Controls.Add(dgvKiralamalar);

            this.ClientSize = new Size(1027, 734);
            this.Controls.Add(this.grpAracEkle);
            this.Controls.Add(this.grpKiralama);
            this.Controls.Add(this.grpAraclar);
            this.Controls.Add(this.grpKiralamalar);
            this.Text = "Araç Kiralama Otomasyonu";
            this.Load += new EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
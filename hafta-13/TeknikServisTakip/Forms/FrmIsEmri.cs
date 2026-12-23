using System;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmIsEmri : Form
    {
        public FrmIsEmri()
        {
            InitializeComponent();
        }

        private void FrmIsEmri_Load(object sender, EventArgs e)
        {
            cmbMusteri.DataSource = Veritabani.MusteriListesiGetir();
            cmbPersonel.DataSource = Veritabani.PersonelListesiGetir();
            cmbCihazTuru.DataSource = Enum.GetValues(typeof(CihazTuru));
            cmbDurum.DataSource = Enum.GetValues(typeof(IsEmriDurumu));
            CihazTuruAlanlariniAyarla();
        }

        private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            CihazTuruAlanlariniAyarla();
        }

        private void CihazTuruAlanlariniAyarla()
        {
            bool pcMi = cmbCihazTuru.SelectedItem is CihazTuru.Bilgisayar;
            lblEk1.Text = pcMi ? "RAM (Zorunlu):" : "İşletim Sistemi (Zorunlu):";
            lblEk2.Visible = pcMi;
            txtEk2.Visible = pcMi;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMusteri.SelectedItem == null || cmbPersonel.SelectedItem == null)
                    throw new ArgumentException("Lütfen müşteri ve personel seçiniz.");

                if (!decimal.TryParse(txtUcret.Text, out decimal ucret))
                    throw new ArgumentException("Lütfen geçerli bir sayısal ücret giriniz.");

                var musteri = (Musteri)cmbMusteri.SelectedItem;
                var personel = (Personel)cmbPersonel.SelectedItem;

                Cihaz cihaz;
                if (cmbCihazTuru.SelectedItem is CihazTuru.Bilgisayar)
                    cihaz = new Bilgisayar(musteri.Id, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtEk1.Text, txtEk2.Text);
                else
                    cihaz = new Telefon(musteri.Id, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtEk1.Text);

                var emir = new IsEmri
                {
                    Musteri = musteri,
                    Personel = personel,
                    Cihaz = cihaz,
                    ArizaAciklamasi = txtAriza.Text,
                    TahminiUcret = ucret,
                    Durum = (IsEmriDurumu)cmbDurum.SelectedItem
                };

                Veritabani.IsEmriEkle(emir);
                MessageBox.Show("İş emri başarıyla oluşturuldu!\n" + cihaz.BilgiGetir(), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMarka.Clear();
                txtModel.Clear();
                txtSeriNo.Clear();
                txtEk1.Clear();
                txtEk2.Clear();
                txtAriza.Clear();
                txtUcret.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

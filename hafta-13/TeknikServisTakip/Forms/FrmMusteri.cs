using System;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmMusteri : Form
    {
        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            dgvMusteriler.DataSource = Veritabani.MusterileriGetirTable();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var musteri = new Musteri(
                    txtAdSoyad.Text,
                    txtTelefon.Text,
                    txtEposta.Text,
                    txtAdres.Text
                );
                Veritabani.MusteriEkle(musteri);
                MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtAdSoyad.Clear();
                txtTelefon.Clear();
                txtEposta.Clear();
                txtAdres.Clear();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

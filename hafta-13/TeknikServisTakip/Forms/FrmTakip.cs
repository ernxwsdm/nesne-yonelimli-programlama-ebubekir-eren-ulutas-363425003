using System;
using System.Data;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmTakip : Form
    {
        public FrmTakip()
        {
            InitializeComponent();
        }

        private void FrmTakip_Load(object sender, EventArgs e)
        {
            Veritabani.Baslat();

            cmbDurumFiltre.Items.Clear();
            cmbDurumFiltre.Items.Add("Tümü");
            foreach (var d in Enum.GetNames(typeof(IsEmriDurumu)))
                cmbDurumFiltre.Items.Add(d);
            cmbDurumFiltre.SelectedIndex = 0;

            cmbYeniDurum.DataSource = Enum.GetValues(typeof(IsEmriDurumu));
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            string filtre = cmbDurumFiltre.SelectedItem?.ToString() ?? "Tümü";
            DataTable dt = Veritabani.IsEmirleriniGetir(filtre, txtArama.Text);
            dgvIsEmirleri.DataSource = dt;

            // Bonus (+2): Dashboard özet sayıları
            DataTable tumu = Veritabani.IsEmirleriniGetir("Tümü", "");
            int bekliyor = 0, inceleniyor = 0, parca = 0, tamam = 0;
            foreach (DataRow row in tumu.Rows)
            {
                switch (row["Durum"].ToString())
                {
                    case "Bekliyor": bekliyor++; break;
                    case "Inceleniyor": inceleniyor++; break;
                    case "ParcaBekliyor": parca++; break;
                    case "Tamamlandi": tamam++; break;
                }
            }
            lblDashboard.Text = $"Toplam: {tumu.Rows.Count} | Bekliyor: {bekliyor} | İnceleniyor: {inceleniyor} | Parça Bekliyor: {parca} | Tamamlandı: {tamam}";
        }

        private void btnYenile_Click(object sender, EventArgs e) => ListeyiYenile();
        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e) => ListeyiYenile();
        private void txtArama_TextChanged(object sender, EventArgs e) => ListeyiYenile();

        private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIsEmirleri.CurrentRow == null) return;
            txtYapilanIslem.Text = dgvIsEmirleri.CurrentRow.Cells["YapilanIslem"].Value?.ToString();
            if (Enum.TryParse(dgvIsEmirleri.CurrentRow.Cells["Durum"].Value?.ToString(), out IsEmriDurumu durum))
                cmbYeniDurum.SelectedItem = durum;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvIsEmirleri.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(dgvIsEmirleri.CurrentRow.Cells["Id"].Value);
                string mevcutDurum = dgvIsEmirleri.CurrentRow.Cells["Durum"].Value.ToString();
                string yeniDurum = cmbYeniDurum.SelectedItem.ToString();

                Veritabani.IsEmriGuncelle(id, mevcutDurum, yeniDurum, txtYapilanIslem.Text);
                MessageBox.Show("İş emri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMusteriAc_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmMusteri()) frm.ShowDialog();
            ListeyiYenile();
        }

        private void btnIsEmriAc_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmIsEmri()) frm.ShowDialog();
            ListeyiYenile();
        }
    }
}

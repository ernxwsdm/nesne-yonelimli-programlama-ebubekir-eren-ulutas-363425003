using System;
using System.Data;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;
using otobus_bileti_satis_sistemi_nyp_proje.Forms;

namespace otobus_bileti_satis_sistemi_nyp_proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            VeriTabani.VeritabaniHazirla();
            SeferleriListele();
        }

        private void SeferleriListele()
        {
            string sorgu = @"
                SELECT 
                    s.SeferID,
                    s.OtobusID,
                    o.Plaka AS [Otobüs Plakası],
                    s.KalkisYeri AS [Kalkış],
                    s.VarisYeri AS [Varış],
                    s.TarihSaat AS [Tarih ve Saat],
                    s.TabanFiyat AS [Fiyat (₺)],
                    (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 0) AS [Boş Koltuk Sayısı]
                FROM Seferler s
                INNER JOIN Otobusler o ON s.OtobusID = o.OtobusID
                ORDER BY s.TarihSaat ASC";

            DataTable dt = VeriTabani.VeriGetir(sorgu);
            dgvSeferler.DataSource = dt;

            if (dgvSeferler.Columns["SeferID"] != null)
                dgvSeferler.Columns["SeferID"].Visible = false;
            if (dgvSeferler.Columns["OtobusID"] != null)
                dgvSeferler.Columns["OtobusID"].Visible = false;
        }

        private void btnSeferEkle_Click(object sender, EventArgs e)
        {
            SeferIslemForm frm = new SeferIslemForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SeferleriListele();
            }
        }

        private void btnSeferGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSeferler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir sefer seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow seciliSatir = dgvSeferler.SelectedRows[0];

            Sefer seciliSefer = new Sefer
            {
                SeferID = Convert.ToInt32(seciliSatir.Cells["SeferID"].Value),
                OtobusID = Convert.ToInt32(seciliSatir.Cells["OtobusID"].Value),
                KalkisYeri = seciliSatir.Cells["Kalkış"].Value.ToString(),
                VarisYeri = seciliSatir.Cells["Varış"].Value.ToString(),
                TarihSaat = Convert.ToDateTime(seciliSatir.Cells["Tarih ve Saat"].Value),
                TabanFiyat = Convert.ToDecimal(seciliSatir.Cells["Fiyat (₺)"].Value)
            };

            SeferIslemForm frm = new SeferIslemForm(seciliSefer);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SeferleriListele();
            }
        }
    }
}

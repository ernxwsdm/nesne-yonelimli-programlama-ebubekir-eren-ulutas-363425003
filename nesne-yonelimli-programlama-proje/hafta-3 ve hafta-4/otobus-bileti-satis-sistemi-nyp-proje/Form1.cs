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
                    (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 0) AS [Boş Koltuk],
                    CAST(
                        (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 1) * 100.0 / 
                        NULLIF((SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID), 0) 
                    AS DECIMAL(5,1)) AS [Doluluk (%)]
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

        private Sefer SeciliSeferiAl(string uyariMesaji)
        {
            if (dgvSeferler.SelectedRows.Count == 0)
            {
                MessageBox.Show(uyariMesaji, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            DataGridViewRow seciliSatir = dgvSeferler.SelectedRows[0];

            return new Sefer
            {
                SeferID = Convert.ToInt32(seciliSatir.Cells["SeferID"].Value),
                OtobusID = Convert.ToInt32(seciliSatir.Cells["OtobusID"].Value),
                KalkisYeri = seciliSatir.Cells["Kalkış"].Value.ToString(),
                VarisYeri = seciliSatir.Cells["Varış"].Value.ToString(),
                TarihSaat = Convert.ToDateTime(seciliSatir.Cells["Tarih ve Saat"].Value),
                TabanFiyat = Convert.ToDecimal(seciliSatir.Cells["Fiyat (₺)"].Value)
            };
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
            Sefer seciliSefer = SeciliSeferiAl("Lütfen güncellemek için listeden bir sefer seçin.");
            if (seciliSefer == null)
                return;

            SeferIslemForm frm = new SeferIslemForm(seciliSefer);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SeferleriListele();
            }
        }

        private void btnKoltukSec_Click(object sender, EventArgs e)
        {
            Sefer seciliSefer = SeciliSeferiAl("Lütfen koltuk seçmek için listeden bir sefer seçin.");
            if (seciliSefer == null)
                return;

            KoltukSecimForm frm = new KoltukSecimForm(seciliSefer);
            frm.ShowDialog();
            SeferleriListele();
        }

        private void btnBiletIptalAc_Click(object sender, EventArgs e)
        {
            BiletIptalForm frm = new BiletIptalForm();
            frm.ShowDialog();
            SeferleriListele();
        }
    }
}

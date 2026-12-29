using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;
using otobus_bileti_satis_sistemi_nyp_proje.Forms;
using otobus_bileti_satis_sistemi_nyp_proje.Tests;

namespace otobus_bileti_satis_sistemi_nyp_proje
{
    public partial class Form1 : Form
    {
        private bool _filtreTemizleniyor = false;

        public Form1()
        {
            InitializeComponent();
            try
            {
                VeriTabani.VeritabaniHazirla();
                SeferleriListele();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Veritabanı hazırlama ve başlangıç yükleme", this);
            }
        }

        private void SeferleriListele()
        {
            try
            {
                string kalkis = txtKalkisAra.Text.Trim();
                string varis = txtVarisAra.Text.Trim();
                bool tarihKullan = chkTarihFiltre.Checked;
                DateTime seciliTarih = dtpTarihAra.Value.Date;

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
                    WHERE (@kalkis = '' OR s.KalkisYeri LIKE '%' + @kalkis + '%')
                      AND (@varis = '' OR s.VarisYeri LIKE '%' + @varis + '%')
                      AND (@tarihKullan = 0 OR CAST(s.TarihSaat AS DATE) = @tarih)
                    ORDER BY s.TarihSaat ASC";

                DataTable dt = VeriTabani.VeriGetir(
                    sorgu,
                    new SqlParameter("@kalkis", kalkis),
                    new SqlParameter("@varis", varis),
                    new SqlParameter("@tarihKullan", tarihKullan ? 1 : 0),
                    new SqlParameter("@tarih", SqlDbType.Date) { Value = seciliTarih }
                );

                dgvSeferler.DataSource = dt;
                SutunGenislikleriniAyarla();

                lblSonucSayisi.Text = dt.Rows.Count == 0 ? "Sonuç yok" : $"{dt.Rows.Count} sefer";
                lblSonucSayisi.ForeColor = dt.Rows.Count == 0 ? Color.Crimson : Color.FromArgb(30, 41, 59);
            }
            catch (Exception ex)
            {
                lblSonucSayisi.Text = "Veri alınamadı";
                lblSonucSayisi.ForeColor = Color.Crimson;
                HataYoneticisi.HataGoster(ex, "Seferleri listeleme", this);
            }
        }

        private void SutunGenislikleriniAyarla()
        {
            if (dgvSeferler.Columns["SeferID"] != null)
                dgvSeferler.Columns["SeferID"].Visible = false;
            if (dgvSeferler.Columns["OtobusID"] != null)
                dgvSeferler.Columns["OtobusID"].Visible = false;

            if (dgvSeferler.Columns["Otobüs Plakası"] != null)
                dgvSeferler.Columns["Otobüs Plakası"].FillWeight = 95;
            if (dgvSeferler.Columns["Kalkış"] != null)
                dgvSeferler.Columns["Kalkış"].FillWeight = 95;
            if (dgvSeferler.Columns["Varış"] != null)
                dgvSeferler.Columns["Varış"].FillWeight = 95;
            if (dgvSeferler.Columns["Tarih ve Saat"] != null)
                dgvSeferler.Columns["Tarih ve Saat"].FillWeight = 135;
            if (dgvSeferler.Columns["Fiyat (₺)"] != null)
                dgvSeferler.Columns["Fiyat (₺)"].FillWeight = 80;
            if (dgvSeferler.Columns["Boş Koltuk"] != null)
                dgvSeferler.Columns["Boş Koltuk"].FillWeight = 75;
            if (dgvSeferler.Columns["Doluluk (%)"] != null)
                dgvSeferler.Columns["Doluluk (%)"].FillWeight = 80;
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            if (!_filtreTemizleniyor)
                SeferleriListele();
        }

        private void chkTarihFiltre_CheckedChanged(object sender, EventArgs e)
        {
            dtpTarihAra.Enabled = chkTarihFiltre.Checked;
            if (!_filtreTemizleniyor)
                SeferleriListele();
        }

        private void dtpTarihAra_ValueChanged(object sender, EventArgs e)
        {
            if (!_filtreTemizleniyor && chkTarihFiltre.Checked)
                SeferleriListele();
        }

        private void btnFiltreTemizle_Click(object sender, EventArgs e)
        {
            _filtreTemizleniyor = true;
            try
            {
                txtKalkisAra.Clear();
                txtVarisAra.Clear();
                chkTarihFiltre.Checked = false;
                dtpTarihAra.Value = DateTime.Today;
            }
            finally
            {
                _filtreTemizleniyor = false;
            }

            SeferleriListele();
        }

        private Sefer SeciliSeferiAl(string uyariMesaji)
        {
            if (dgvSeferler.SelectedRows.Count == 0)
            {
                MessageBox.Show(uyariMesaji, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            DataGridViewRow seciliSatir = dgvSeferler.SelectedRows[0];
            if (seciliSatir.Cells["SeferID"].Value == null || seciliSatir.Cells["SeferID"].Value == DBNull.Value)
            {
                MessageBox.Show("Seçili satır geçerli bir sefer içermiyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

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
            try
            {
                SeferIslemForm frm = new SeferIslemForm();
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    SeferleriListele();
                }
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Sefer ekleme ekranını açma", this);
            }
        }

        private void btnSeferGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                Sefer seciliSefer = SeciliSeferiAl("Lütfen güncellemek için listeden bir sefer seçin.");
                if (seciliSefer == null)
                    return;

                SeferIslemForm frm = new SeferIslemForm(seciliSefer);
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    SeferleriListele();
                }
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Sefer güncelleme ekranını açma", this);
            }
        }

        private void btnKoltukSec_Click(object sender, EventArgs e)
        {
            try
            {
                Sefer seciliSefer = SeciliSeferiAl("Lütfen koltuk seçmek için listeden bir sefer seçin.");
                if (seciliSefer == null)
                    return;

                KoltukSecimForm frm = new KoltukSecimForm(seciliSefer);
                frm.ShowDialog(this);
                SeferleriListele();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Koltuk seçimi ve bilet satış ekranını açma", this);
            }
        }

        private void btnBiletIptalAc_Click(object sender, EventArgs e)
        {
            try
            {
                BiletIptalForm frm = new BiletIptalForm();
                frm.ShowDialog(this);
                SeferleriListele();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Bilet iptal ekranını açma", this);
            }
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            try
            {
                RaporlarForm frm = new RaporlarForm();
                frm.ShowDialog(this);
                SeferleriListele();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Raporlar ekranını açma", this);
            }
        }
        private void btnTestler_Click(object sender, EventArgs e)
        {
            try
            {
                OtomatikTestRunner.TestPenceresiniAc(this);
                SeferleriListele();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Otomatik test çalıştırma", this);
            }
        }
    }
}

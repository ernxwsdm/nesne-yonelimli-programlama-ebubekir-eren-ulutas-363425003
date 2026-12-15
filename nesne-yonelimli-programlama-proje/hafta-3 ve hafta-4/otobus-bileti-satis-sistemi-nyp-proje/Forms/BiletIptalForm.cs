using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    public partial class BiletIptalForm : Form
    {
        public BiletIptalForm()
        {
            InitializeComponent();
            AktifBiletleriListele();
        }

        private void AktifBiletleriListele(string filtre = "")
        {
            string sorgu = @"
                SELECT 
                    b.BiletID,
                    b.KoltukID,
                    y.AdSoyad AS [Yolcu Adı],
                    y.TC AS [T.C. No],
                    (s.KalkisYeri + ' → ' + s.VarisYeri) AS [Güzergah],
                    s.TarihSaat AS [Sefer Tarihi],
                    k.KoltukNo AS [Koltuk No],
                    b.BiletTuru AS [Bilet Türü],
                    b.OdenenTutar AS [Tutar (₺)]
                FROM Biletler b
                INNER JOIN Yolcular y ON b.YolcuID = y.YolcuID
                INNER JOIN Seferler s ON b.SeferID = s.SeferID
                INNER JOIN Koltuklar k ON b.KoltukID = k.KoltukID
                WHERE b.IptalMi = 0
                  AND (@filtre = '' OR y.AdSoyad LIKE '%' + @filtre + '%' OR y.TC LIKE '%' + @filtre + '%')
                ORDER BY b.BiletID DESC";

            DataTable dt = VeriTabani.VeriGetir(sorgu, new SqlParameter("@filtre", filtre.Trim()));
            dgvBiletler.DataSource = dt;

            if (dgvBiletler.Columns["BiletID"] != null)
                dgvBiletler.Columns["BiletID"].Visible = false;
            if (dgvBiletler.Columns["KoltukID"] != null)
                dgvBiletler.Columns["KoltukID"].Visible = false;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            AktifBiletleriListele(txtAra.Text);
        }

        private void btnBiletIptal_Click(object sender, EventArgs e)
        {
            if (dgvBiletler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal etmek için listeden bir bilet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow satir = dgvBiletler.SelectedRows[0];
            int biletId = Convert.ToInt32(satir.Cells["BiletID"].Value);
            int koltukId = Convert.ToInt32(satir.Cells["KoltukID"].Value);
            string yolcuAd = satir.Cells["Yolcu Adı"].Value.ToString();
            string tc = satir.Cells["T.C. No"].Value.ToString();
            string guzergah = satir.Cells["Güzergah"].Value.ToString();
            int koltukNo = Convert.ToInt32(satir.Cells["Koltuk No"].Value);
            decimal tutar = Convert.ToDecimal(satir.Cells["Tutar (₺)"].Value);

            DialogResult onay = MessageBox.Show(
                $"{yolcuAd} adına kayıtlı {guzergah} ({koltukNo} nolu koltuk) biletini iptal etmek istediğinize emin misiniz?",
                "Bilet İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
                return;

            // 1. Bileti veritabanında iptal olarak işaretle
            VeriTabani.SorguCalistir(
                "UPDATE Biletler SET IptalMi = 1 WHERE BiletID = @biletId",
                new SqlParameter("@biletId", biletId)
            );

            // 2. Koltuğu tekrar boşa çıkar
            VeriTabani.SorguCalistir(
                "UPDATE Koltuklar SET DoluMu = 0 WHERE KoltukID = @koltukId",
                new SqlParameter("@koltukId", koltukId)
            );

            // 3. IDisposable using bloğu ile dosyaya iptal logu yaz ve kaynağı hemen serbest bırak
            using (BiletIptalLogger logger = new BiletIptalLogger())
            {
                logger.IptalLoguYaz(biletId, yolcuAd, tc, guzergah, koltukNo, tutar);
            }

            MessageBox.Show("Bilet iptal edildi, koltuk boşa çıkarıldı ve iptal kaydı log dosyasına yazıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AktifBiletleriListele(txtAra.Text);
        }

        private void btnLogGoster_Click(object sender, EventArgs e)
        {
            string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "iptal_loglari.txt");
            if (!File.Exists(logYolu))
            {
                MessageBox.Show("Henüz kaydedilmiş bir bilet iptal logu bulunmuyor.", "Log Kayıtları", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string icerik = File.ReadAllText(logYolu);
            MessageBox.Show(string.IsNullOrWhiteSpace(icerik) ? "Log dosyası boş." : icerik, "Bilet İptal Logları (iptal_loglari.txt)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

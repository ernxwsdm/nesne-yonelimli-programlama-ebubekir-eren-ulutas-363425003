using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    public partial class RaporlarForm : Form
    {
        public RaporlarForm()
        {
            InitializeComponent();
            SeferRaporunuGetir();
            GunlukRaporuGetir(tumGunler: true);
        }

        private void SeferRaporunuGetir()
        {
            try
            {
                string sorgu = @"
                    SELECT
                        o.Plaka AS [Otobüs Plakası],
                        (s.KalkisYeri + N' → ' + s.VarisYeri) AS [Güzergah],
                        s.TarihSaat AS [Tarih ve Saat],
                        (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID) AS [Toplam Koltuk],
                        (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 1) AS [Dolu Koltuk],
                        (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 0) AS [Boş Koltuk],
                        CAST(
                            (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID AND k.DoluMu = 1) * 100.0 /
                            NULLIF((SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = s.SeferID), 0)
                        AS DECIMAL(5,1)) AS [Doluluk (%)],
                        (SELECT COUNT(*) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 0) AS [Aktif Bilet],
                        (SELECT COUNT(*) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 1) AS [İptal Bilet],
                        ISNULL((SELECT SUM(b.OdenenTutar) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 0), 0) AS [Net Gelir (₺)]
                    FROM Seferler s
                    INNER JOIN Otobusler o ON s.OtobusID = o.OtobusID
                    ORDER BY s.TarihSaat ASC";

                DataTable dt = VeriTabani.VeriGetir(sorgu);
                dgvSeferRapor.DataSource = dt;
                SeferSutunGenislikleriniAyarla();

                List<Fiyat> gelirler = new List<Fiyat>();
                int toplamAktif = 0;
                int toplamIptal = 0;
                double dolulukToplam = 0;

                foreach (DataRow row in dt.Rows)
                {
                    decimal gelir = row["Net Gelir (₺)"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Net Gelir (₺)"]);
                    gelirler.Add(new Fiyat(gelir));

                    toplamAktif += row["Aktif Bilet"] == DBNull.Value ? 0 : Convert.ToInt32(row["Aktif Bilet"]);
                    toplamIptal += row["İptal Bilet"] == DBNull.Value ? 0 : Convert.ToInt32(row["İptal Bilet"]);
                    dolulukToplam += row["Doluluk (%)"] == DBNull.Value ? 0 : Convert.ToDouble(row["Doluluk (%)"]);
                }

                Fiyat toplamGelir = Fiyat.TopluTopla(gelirler);
                double ortDoluluk = dt.Rows.Count > 0 ? dolulukToplam / dt.Rows.Count : 0;

                lblSeferOzet.Text = $"Toplam Sefer: {dt.Rows.Count}   |   Ort. Doluluk: %{ortDoluluk:0.0}   |   Aktif Bilet: {toplamAktif}   |   İptal: {toplamIptal}   |   Toplam Net Gelir: {toplamGelir}";
            }
            catch (Exception ex)
            {
                lblSeferOzet.Text = "Sefer raporu yüklenemedi.";
                HataYoneticisi.HataGoster(ex, "Sefer doluluk ve gelir raporu", this);
            }
        }

        private void SeferSutunGenislikleriniAyarla()
        {
            if (dgvSeferRapor.Columns["Otobüs Plakası"] != null) dgvSeferRapor.Columns["Otobüs Plakası"].FillWeight = 95;
            if (dgvSeferRapor.Columns["Güzergah"] != null) dgvSeferRapor.Columns["Güzergah"].FillWeight = 160;
            if (dgvSeferRapor.Columns["Tarih ve Saat"] != null) dgvSeferRapor.Columns["Tarih ve Saat"].FillWeight = 125;
            if (dgvSeferRapor.Columns["Toplam Koltuk"] != null) dgvSeferRapor.Columns["Toplam Koltuk"].FillWeight = 65;
            if (dgvSeferRapor.Columns["Dolu Koltuk"] != null) dgvSeferRapor.Columns["Dolu Koltuk"].FillWeight = 60;
            if (dgvSeferRapor.Columns["Boş Koltuk"] != null) dgvSeferRapor.Columns["Boş Koltuk"].FillWeight = 60;
            if (dgvSeferRapor.Columns["Doluluk (%)"] != null) dgvSeferRapor.Columns["Doluluk (%)"].FillWeight = 70;
            if (dgvSeferRapor.Columns["Aktif Bilet"] != null) dgvSeferRapor.Columns["Aktif Bilet"].FillWeight = 60;
            if (dgvSeferRapor.Columns["İptal Bilet"] != null) dgvSeferRapor.Columns["İptal Bilet"].FillWeight = 60;
            if (dgvSeferRapor.Columns["Net Gelir (₺)"] != null) dgvSeferRapor.Columns["Net Gelir (₺)"].FillWeight = 85;
        }

        private void GunlukRaporuGetir(bool tumGunler)
        {
            try
            {
                DateTime seciliTarih = dtpGun.Value.Date;

                string ozetSorgu = @"
                    SELECT
                        CAST(b.SatisTarihi AS DATE) AS [Satış Tarihi],
                        COUNT(CASE WHEN b.IptalMi = 0 THEN 1 END) AS [Satılan Bilet],
                        COUNT(CASE WHEN b.IptalMi = 1 THEN 1 END) AS [İptal Edilen],
                        ISNULL(SUM(CASE WHEN b.IptalMi = 0 THEN b.OdenenTutar ELSE 0 END), 0) AS [Net Gelir (₺)]
                    FROM Biletler b
                    WHERE (@tumGunler = 1 OR CAST(b.SatisTarihi AS DATE) = @seciliTarih)
                    GROUP BY CAST(b.SatisTarihi AS DATE)
                    ORDER BY CAST(b.SatisTarihi AS DATE) DESC";

                DataTable dtOzet = VeriTabani.VeriGetir(
                    ozetSorgu,
                    new SqlParameter("@tumGunler", tumGunler ? 1 : 0),
                    new SqlParameter("@seciliTarih", SqlDbType.Date) { Value = seciliTarih }
                );
                dgvGunlukOzet.DataSource = dtOzet;

                string detaySorgu = @"
                    SELECT
                        b.SatisTarihi AS [Satış Zamanı],
                        y.AdSoyad AS [Yolcu],
                        (s.KalkisYeri + N' → ' + s.VarisYeri) AS [Güzergah],
                        k.KoltukNo AS [Koltuk],
                        b.BiletTuru AS [Bilet Türü],
                        b.OdenenTutar AS [Tutar (₺)],
                        CASE WHEN b.IptalMi = 1 THEN 'İptal' ELSE 'Aktif' END AS [Durum]
                    FROM Biletler b
                    INNER JOIN Yolcular y ON b.YolcuID = y.YolcuID
                    INNER JOIN Seferler s ON b.SeferID = s.SeferID
                    INNER JOIN Koltuklar k ON b.KoltukID = k.KoltukID
                    WHERE (@tumGunler = 1 OR CAST(b.SatisTarihi AS DATE) = @seciliTarih)
                    ORDER BY b.SatisTarihi DESC";

                DataTable dtDetay = VeriTabani.VeriGetir(
                    detaySorgu,
                    new SqlParameter("@tumGunler", tumGunler ? 1 : 0),
                    new SqlParameter("@seciliTarih", SqlDbType.Date) { Value = seciliTarih }
                );
                dgvGunlukDetay.DataSource = dtDetay;

                if (dgvGunlukDetay.Columns["Güzergah"] != null)
                    dgvGunlukDetay.Columns["Güzergah"].FillWeight = 155;
                if (dgvGunlukDetay.Columns["Satış Zamanı"] != null)
                    dgvGunlukDetay.Columns["Satış Zamanı"].FillWeight = 125;

                List<Fiyat> gelirler = new List<Fiyat>();
                int satilan = 0;
                int iptal = 0;

                foreach (DataRow row in dtOzet.Rows)
                {
                    satilan += row["Satılan Bilet"] == DBNull.Value ? 0 : Convert.ToInt32(row["Satılan Bilet"]);
                    iptal += row["İptal Edilen"] == DBNull.Value ? 0 : Convert.ToInt32(row["İptal Edilen"]);
                    decimal tutar = row["Net Gelir (₺)"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Net Gelir (₺)"]);
                    gelirler.Add(new Fiyat(tutar));
                }

                Fiyat toplam = Fiyat.TopluTopla(gelirler);
                string kapsam = tumGunler ? "Tüm Günler" : seciliTarih.ToString("dd.MM.yyyy");
                lblGunlukOzet.Text = $"[{kapsam}]   Satılan Bilet: {satilan}   |   İptal Edilen: {iptal}   |   Toplam Net Gelir: {toplam}";
            }
            catch (Exception ex)
            {
                lblGunlukOzet.Text = "Günlük satış raporu yüklenemedi.";
                HataYoneticisi.HataGoster(ex, "Günlük satış raporu", this);
            }
        }

        private void btnSeferRaporYenile_Click(object sender, EventArgs e)
        {
            SeferRaporunuGetir();
        }

        private void btnGunlukGetir_Click(object sender, EventArgs e)
        {
            GunlukRaporuGetir(tumGunler: false);
        }

        private void btnTumGunler_Click(object sender, EventArgs e)
        {
            GunlukRaporuGetir(tumGunler: true);
        }
    }
}

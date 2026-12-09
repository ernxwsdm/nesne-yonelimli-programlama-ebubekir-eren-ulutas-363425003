using System.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    public partial class Form1 : Form
    {
        private readonly string baglantiCumlesi = @"Server=(localdb)\MSSQLLocalDB;Database=AracKiralamaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private int seciliAracId = 0;
        private string seciliAracDurum = string.Empty;
        private decimal seciliAracGunlukUcret = 0m;
        private string seciliAracYakitTuru = string.Empty;
        private string seciliAracMarka = string.Empty;
        private string seciliAracModel = string.Empty;
        private string seciliAracRenk = string.Empty;
        private int seciliAracYili = DateTime.Now.Year;
        private int seciliAracKapi = 4;
        private string seciliAracVites = "Otomatik";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ComboBoxlariDoldur();
            nudUretimYili.Minimum = 1950;
            nudUretimYili.Maximum = DateTime.Now.Year + 1;
            nudUretimYili.Value = DateTime.Now.Year;

            nudKapiSayisi.Minimum = 2;
            nudKapiSayisi.Maximum = 6;
            nudKapiSayisi.Value = 4;

            nudGunSayisi.Minimum = 0;
            nudGunSayisi.Maximum = 365;
            nudGunSayisi.Value = 1;

            AraclariListele();
            KiralamalariListele();
            GunlukGeliriGuncelle();
            KiralamaAlanlariniTemizle();
        }

        private void ComboBoxlariDoldur()
        {
            cmbYakitTuru.Items.Clear();
            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            cmbYakitTuru.SelectedIndex = 0;

            cmbVitesTuru.Items.Clear();
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });
            cmbVitesTuru.SelectedIndex = 0;
        }

        private void AraclariListele(string aramaMetni = "", bool sadeceMusait = false)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret,
                               KapiSayisi, YakitTuru, VitesTuru, Durum
                        FROM dbo.Araclar
                        WHERE 1 = 1";

                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sql += " AND (Marka LIKE @Arama OR Model LIKE @Arama)";
                    }

                    if (sadeceMusait)
                    {
                        sql += " AND Durum = N'Müsait'";
                    }

                    sql += " ORDER BY AracId DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaMetni))
                        {
                            cmd.Parameters.AddWithValue("@Arama", "%" + aramaMetni.Trim() + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvAraclar.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken hata oluştu: " + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT
                            k.KiralamaId,
                            k.AracId,
                            (a.Marka + ' ' + a.Model) AS Arac,
                            k.MusteriAdSoyad,
                            k.Telefon,
                            k.BaslangicTarihi,
                            k.GunSayisi,
                            k.ToplamUcret,
                            k.TeslimDurumu
                        FROM dbo.Kiralamalar k
                        INNER JOIN dbo.Araclar a ON k.AracId = a.AracId
                        ORDER BY k.KiralamaId DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvKiralamalar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama kayıtları listelenirken hata oluştu: " + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukGeliriGuncelle()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT ISNULL(SUM(ToplamUcret), 0)
                        FROM dbo.Kiralamalar
                        WHERE CAST(BaslangicTarihi AS DATE) = CAST(GETDATE() AS DATE)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        object sonuc = cmd.ExecuteScalar();
                        decimal gelir = Convert.ToDecimal(sonuc ?? 0m);
                        lblGunlukGelir.Text = $"Bugünkü Kiralama Geliri: {gelir.ToString("N2", new CultureInfo("tr-TR"))} TL";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük gelir hesaplanırken hata oluştu: " + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            txtGunlukUcret.Clear();
            nudUretimYili.Value = DateTime.Now.Year;
            nudKapiSayisi.Value = 4;
            if (cmbYakitTuru.Items.Count > 0) cmbYakitTuru.SelectedIndex = 0;
            if (cmbVitesTuru.Items.Count > 0) cmbVitesTuru.SelectedIndex = 0;
            txtMarka.Focus();
        }

        private void KiralamaAlanlariniTemizle()
        {
            seciliAracId = 0;
            seciliAracDurum = string.Empty;
            seciliAracGunlukUcret = 0m;
            txtSecilenAracId.Text = string.Empty;
            lblSeciliAracBilgi.Text = "Seçili Araç: Yok";
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Today;
            nudGunSayisi.Value = 1;
            lblToplamUcret.Text = "0,00 TL";
        }

        private void SecilenAracBilgileriniGetir()
        {
            if (dgvAraclar.CurrentRow == null || dgvAraclar.CurrentRow.IsNewRow)
                return;

            DataGridViewRow row = dgvAraclar.CurrentRow;
            if (row.Cells["AracId"].Value == null || row.Cells["AracId"].Value == DBNull.Value)
                return;

            seciliAracId = Convert.ToInt32(row.Cells["AracId"].Value);
            seciliAracMarka = row.Cells["Marka"].Value?.ToString() ?? "";
            seciliAracModel = row.Cells["Model"].Value?.ToString() ?? "";
            seciliAracRenk = row.Cells["Renk"].Value?.ToString() ?? "";
            seciliAracYili = row.Cells["UretimYili"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["UretimYili"].Value)
                : DateTime.Now.Year;
            seciliAracGunlukUcret = row.Cells["GunlukUcret"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["GunlukUcret"].Value)
                : 0m;
            seciliAracKapi = row.Cells["KapiSayisi"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["KapiSayisi"].Value)
                : 4;
            seciliAracYakitTuru = row.Cells["YakitTuru"].Value?.ToString() ?? "Benzin";
            seciliAracVites = row.Cells["VitesTuru"].Value?.ToString() ?? "Manuel";
            seciliAracDurum = row.Cells["Durum"].Value?.ToString() ?? "Müsait";

            txtSecilenAracId.Text = seciliAracId.ToString();
            lblSeciliAracBilgi.Text = $"#{seciliAracId} - {seciliAracMarka} {seciliAracModel} ({seciliAracDurum}) - {seciliAracGunlukUcret:N2} TL/gün";
            lblToplamUcret.Text = "0,00 TL";
        }

        private void AracDurumGuncelle(int id, string durum, SqlConnection conn, SqlTransaction tx = null)
        {
            string sql = "UPDATE dbo.Araclar SET Durum = @Durum WHERE AracId = @AracId";
            using (SqlCommand cmd = tx != null
                ? new SqlCommand(sql, conn, tx)
                : new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Durum", durum);
                cmd.Parameters.AddWithValue("@AracId", id);
                cmd.ExecuteNonQuery();
            }
        }

        private bool AracGirisleriniDogrula(out int uretimYili, out decimal gunlukUcret)
        {
            uretimYili = 0;
            gunlukUcret = 0m;

            if (string.IsNullOrWhiteSpace(txtMarka.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Marka ve model alanları boş bırakılamaz.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRenk.Text))
            {
                MessageBox.Show("Renk alanı boş bırakılamaz.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            uretimYili = (int)nudUretimYili.Value;
            if (uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçerli bir üretim yılı giriniz.",
                    "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string ucretText = txtGunlukUcret.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(ucretText, NumberStyles.Any, CultureInfo.InvariantCulture, out gunlukUcret) || gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0'dan büyük geçerli bir sayı olmalıdır.",
                    "Geçersiz Ücret", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbYakitTuru.SelectedItem == null || cmbVitesTuru.SelectedItem == null)
            {
                MessageBox.Show("Yakıt türü ve vites türü seçilmelidir.",
                    "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Otomobil SeciliOtomobilNesnesiOlustur()
        {
            return new Otomobil(
                seciliAracMarka,
                seciliAracModel,
                seciliAracRenk,
                seciliAracYili,
                seciliAracGunlukUcret,
                seciliAracKapi,
                seciliAracYakitTuru,
                seciliAracVites
            );
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            if (!AracGirisleriniDogrula(out int uretimYili, out decimal gunlukUcret))
                return;

            try
            {
                Otomobil yeniOtomobil = new Otomobil(
                    txtMarka.Text.Trim(),
                    txtModel.Text.Trim(),
                    txtRenk.Text.Trim(),
                    uretimYili,
                    gunlukUcret,
                    (int)nudKapiSayisi.Value,
                    cmbYakitTuru.SelectedItem.ToString(),
                    cmbVitesTuru.SelectedItem.ToString()
                );

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        INSERT INTO dbo.Araclar
                            (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                        VALUES
                            (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, @Durum)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Marka", yeniOtomobil.Marka);
                        cmd.Parameters.AddWithValue("@Model", yeniOtomobil.Model);
                        cmd.Parameters.AddWithValue("@Renk", yeniOtomobil.Renk);
                        cmd.Parameters.AddWithValue("@UretimYili", yeniOtomobil.UretimYili);
                        cmd.Parameters.AddWithValue("@GunlukUcret", yeniOtomobil.GunlukUcret);
                        cmd.Parameters.AddWithValue("@KapiSayisi", yeniOtomobil.KapiSayisi);
                        cmd.Parameters.AddWithValue("@YakitTuru", yeniOtomobil.YakitTuru);
                        cmd.Parameters.AddWithValue("@VitesTuru", yeniOtomobil.VitesTuru);
                        cmd.Parameters.AddWithValue("@Durum", "Müsait");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç başarıyla eklendi: " + yeniOtomobil.AracBilgiGetir(),
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AlanlariTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenAracBilgileriniGetir();
            }
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen önce listeden bir araç seçiniz.",
                    "Araç Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı 0 olamaz. En az 1 gün giriniz.",
                    "Geçersiz Gün Sayısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Otomobil otomobil = SeciliOtomobilNesnesiOlustur();
                decimal toplamUcret = otomobil.KiralamaUcretiHesapla(gunSayisi);
                lblToplamUcret.Text = $"{toplamUcret.ToString("N2", new CultureInfo("tr-TR"))} TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ücret hesaplanırken hata oluştu: " + ex.Message,
                    "Hesaplama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen kiralama yapılacak aracı seçiniz.",
                    "Araç Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(seciliAracDurum, "Müsait", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu araç şu anda 'Kirada' durumundadır, tekrar kiralanamaz.",
                    "Araç Müsait Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMusteri.Text))
            {
                MessageBox.Show("Müşteri adı soyadı boş bırakılamaz.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı 1 veya daha büyük olmalıdır.",
                    "Geçersiz Gün Sayısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Otomobil otomobil = SeciliOtomobilNesnesiOlustur();
                decimal toplamUcret = otomobil.KiralamaUcretiHesapla(gunSayisi);
                lblToplamUcret.Text = $"{toplamUcret.ToString("N2", new CultureInfo("tr-TR"))} TL";

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        string insertSql = @"
                            INSERT INTO dbo.Kiralamalar
                                (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                            VALUES
                                (@AracId, @MusteriAdSoyad, @Telefon, @BaslangicTarihi, @GunSayisi, @ToplamUcret, @TeslimDurumu)";

                        using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@AracId", seciliAracId);
                            cmd.Parameters.AddWithValue("@MusteriAdSoyad", txtMusteri.Text.Trim());
                            cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                            cmd.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.Date);
                            cmd.Parameters.AddWithValue("@GunSayisi", gunSayisi);
                            cmd.Parameters.AddWithValue("@ToplamUcret", toplamUcret);
                            cmd.Parameters.AddWithValue("@TeslimDurumu", "Kirada");
                            cmd.ExecuteNonQuery();
                        }

                        AracDurumGuncelle(seciliAracId, "Kirada", conn, tx);
                        tx.Commit();
                    }
                }

                MessageBox.Show($"Kiralama tamamlandı. Toplam Ücret: {toplamUcret:N2} TL",
                    "Kiralama Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
                KiralamalariListele();
                GunlukGeliriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama işlemi sırasında hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen teslim alınacak aracı seçiniz.",
                    "Araç Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(seciliAracDurum, "Kirada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Seçilen araç şu anda kirada değil.",
                    "Geçersiz İşlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        string updateKiralamaSql = @"
                            UPDATE dbo.Kiralamalar
                            SET TeslimDurumu = N'Teslim Edildi'
                            WHERE AracId = @AracId AND TeslimDurumu = N'Kirada'";

                        using (SqlCommand cmd = new SqlCommand(updateKiralamaSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@AracId", seciliAracId);
                            cmd.ExecuteNonQuery();
                        }

                        AracDurumGuncelle(seciliAracId, "Müsait", conn, tx);
                        tx.Commit();
                    }
                }

                MessageBox.Show("Araç teslim alındı ve durumu 'Müsait' olarak güncellendi.",
                    "Teslim Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
                KiralamalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen silinecek aracı seçiniz.",
                    "Araç Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();

                    string kontrolSql = "SELECT COUNT(*) FROM dbo.Kiralamalar WHERE AracId = @AracId";
                    using (SqlCommand kontrolCmd = new SqlCommand(kontrolSql, conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@AracId", seciliAracId);
                        int kayitSayisi = Convert.ToInt32(kontrolCmd.ExecuteScalar());
                        if (kayitSayisi > 0)
                        {
                            MessageBox.Show("Kiralama geçmişi bulunan araç silinemez.",
                                "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string silSql = "DELETE FROM dbo.Araclar WHERE AracId = @AracId";
                    using (SqlCommand silCmd = new SqlCommand(silSql, conn))
                    {
                        silCmd.Parameters.AddWithValue("@AracId", seciliAracId);
                        silCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç kaydı silindi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç silinirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
        }

        private void chkSadeceMusait_CheckedChanged(object sender, EventArgs e)
        {
            AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
        }
    }
}
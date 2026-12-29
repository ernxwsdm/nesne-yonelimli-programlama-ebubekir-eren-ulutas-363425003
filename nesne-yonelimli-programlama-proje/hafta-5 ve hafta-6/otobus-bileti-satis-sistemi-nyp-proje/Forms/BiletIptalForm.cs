using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;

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
            try
            {
                string sorgu = @"
                    SELECT 
                        b.BiletID,
                        b.KoltukID,
                        y.AdSoyad AS [Yolcu Adı],
                        y.TC AS [T.C. No],
                        (s.KalkisYeri + N' → ' + s.VarisYeri) AS [Güzergah],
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
                if (dgvBiletler.Columns["Güzergah"] != null)
                    dgvBiletler.Columns["Güzergah"].FillWeight = 145;
                if (dgvBiletler.Columns["Sefer Tarihi"] != null)
                    dgvBiletler.Columns["Sefer Tarihi"].FillWeight = 125;
                if (dgvBiletler.Columns["Koltuk No"] != null)
                    dgvBiletler.Columns["Koltuk No"].FillWeight = 70;
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Aktif biletleri listeleme", this);
            }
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

            try
            {
                DataGridViewRow satir = dgvBiletler.SelectedRows[0];
                int biletId = Convert.ToInt32(satir.Cells["BiletID"].Value);
                int koltukId = Convert.ToInt32(satir.Cells["KoltukID"].Value);
                string yolcuAd = satir.Cells["Yolcu Adı"].Value.ToString();
                string tc = satir.Cells["T.C. No"].Value.ToString();
                string guzergah = satir.Cells["Güzergah"].Value.ToString();
                DateTime seferTarihi = Convert.ToDateTime(satir.Cells["Sefer Tarihi"].Value);
                int koltukNo = Convert.ToInt32(satir.Cells["Koltuk No"].Value);
                decimal tutar = Convert.ToDecimal(satir.Cells["Tutar (₺)"].Value);

                IptalHesapSonucu hesap = Dogrulama.IptalTutariHesapla(tutar, seferTarihi, DateTime.Now);

                if (!hesap.IptalEdilebilirMi)
                {
                    MessageBox.Show(hesap.Mesaj, "İptal Edilemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string onayMetni;
                MessageBoxIcon ikon;
                string logNot;

                if (hesap.KesintiUygulandiMi)
                {
                    onayMetni =
                        $"{yolcuAd} adına kayıtlı {guzergah} (Koltuk {koltukNo}) bileti iptal edilecek.\n\n" +
                        $"UYARI: {hesap.Mesaj}\n\n" +
                        $"Ödenen Tutar: {hesap.OdenenFiyat}\n" +
                        $"Kesinti Tutarı: {hesap.KesintiFiyat}\n" +
                        $"İade Edilecek Tutar: {hesap.IadeFiyat}\n\n" +
                        "Kesintili iptali onaylıyor musunuz?";
                    ikon = MessageBoxIcon.Warning;
                    logNot = $"1 saatten az - %{(int)(Dogrulama.YakinSeferKesintiOrani * 100)} kesintili";
                }
                else
                {
                    onayMetni =
                        $"{yolcuAd} adına kayıtlı {guzergah} (Koltuk {koltukNo}) bileti iptal edilecek.\n\n" +
                        $"{hesap.Mesaj}\n" +
                        $"İade Edilecek Tutar: {hesap.IadeFiyat}\n\n" +
                        "İptal işlemini onaylıyor musunuz?";
                    ikon = MessageBoxIcon.Question;
                    logNot = "Standart tam iade";
                }

                DialogResult onay = MessageBox.Show(
                    onayMetni,
                    "Bilet İptal Onayı",
                    MessageBoxButtons.YesNo,
                    ikon,
                    MessageBoxDefaultButton.Button2
                );

                if (onay != DialogResult.Yes)
                    return;

                // Bilet iptali ve koltuk boşaltma işlemini tek transaction içinde güvenli uygula
                string iptalSorgusu = @"
                    BEGIN TRY
                        BEGIN TRANSACTION;
                        UPDATE Biletler SET IptalMi = 1 WHERE BiletID = @biletId AND IptalMi = 0;
                        UPDATE Koltuklar SET DoluMu = 0 WHERE KoltukID = @koltukId;
                        COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
                        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH";

                VeriTabani.SorguCalistir(
                    iptalSorgusu,
                    new SqlParameter("@biletId", biletId),
                    new SqlParameter("@koltukId", koltukId)
                );

                // IDisposable using bloğu ile dosyaya kesinti/iade detaylı iptal logu yaz
                using (BiletIptalLogger logger = new BiletIptalLogger())
                {
                    logger.IptalLoguYaz(biletId, yolcuAd, tc, guzergah, koltukNo, tutar, hesap.KesintiFiyat.Tutar, logNot);
                }

                string sonucMesaji = hesap.KesintiUygulandiMi
                    ? $"Bilet kesintili olarak iptal edildi.\n\nKesinti: {hesap.KesintiFiyat}\nİade: {hesap.IadeFiyat}\n\nKoltuk boşa çıkarıldı ve log kaydedildi."
                    : $"Bilet iptal edildi.\n\nİade: {hesap.IadeFiyat}\n\nKoltuk boşa çıkarıldı ve log kaydedildi.";

                MessageBox.Show(sonucMesaji, "İptal Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AktifBiletleriListele(txtAra.Text);
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Bilet iptal işlemi", this);
            }
        }

        private void btnLogGoster_Click(object sender, EventArgs e)
        {
            try
            {
                string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "iptal_loglari.txt");
                if (!File.Exists(logYolu))
                {
                    MessageBox.Show("Henüz kaydedilmiş bir bilet iptal logu bulunmuyor.", "Log Kayıtları", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] satirlar = File.ReadAllLines(logYolu, Encoding.UTF8);
                DataTable dtLog = LogTablosuOlustur(satirlar, out Fiyat toplamOdenen, out Fiyat toplamKesinti, out Fiyat toplamIade);

                if (dtLog.Rows.Count == 0)
                {
                    MessageBox.Show("Log dosyası boş.", "Log Kayıtları", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LogPenceresiniGoster(dtLog, logYolu, toplamOdenen, toplamKesinti, toplamIade);
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "İptal loglarını görüntüleme", this);
            }
        }

        private DataTable LogTablosuOlustur(string[] satirlar, out Fiyat toplamOdenen, out Fiyat toplamKesinti, out Fiyat toplamIade)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Tarih / Saat", typeof(string));
            dt.Columns.Add("Bilet ID", typeof(string));
            dt.Columns.Add("Yolcu", typeof(string));
            dt.Columns.Add("T.C. No", typeof(string));
            dt.Columns.Add("Sefer", typeof(string));
            dt.Columns.Add("Koltuk", typeof(string));
            dt.Columns.Add("Ödenen", typeof(decimal));
            dt.Columns.Add("Kesinti", typeof(decimal));
            dt.Columns.Add("İade", typeof(decimal));
            dt.Columns.Add("Açıklama", typeof(string));

            List<Fiyat> odenenListe = new List<Fiyat>();
            List<Fiyat> kesintiListe = new List<Fiyat>();
            List<Fiyat> iadeListe = new List<Fiyat>();

            for (int i = satirlar.Length - 1; i >= 0; i--)
            {
                string satir = satirlar[i];
                if (string.IsNullOrWhiteSpace(satir))
                    continue;

                string tarihSaat = "";
                string biletId = "";
                string yolcu = "";
                string tc = "";
                string sefer = "";
                string koltuk = "";
                decimal odenen = 0m;
                decimal kesinti = 0m;
                decimal iade = 0m;
                string aciklama = "";

                string[] parcalar = satir.Split('|');

                string bas = parcalar[0].Trim();
                int koseliAc = bas.IndexOf('[');
                int koseliKapa = bas.IndexOf(']');
                if (koseliAc >= 0 && koseliKapa > koseliAc)
                {
                    tarihSaat = bas.Substring(koseliAc + 1, koseliKapa - koseliAc - 1).Trim();
                }

                for (int j = 1; j < parcalar.Length; j++)
                {
                    string parca = parcalar[j].Trim();
                    int ikiNokta = parca.IndexOf(':');
                    if (ikiNokta <= 0)
                        continue;

                    string anahtar = parca.Substring(0, ikiNokta).Trim();
                    string deger = parca.Substring(ikiNokta + 1).Trim();

                    switch (anahtar)
                    {
                        case "BiletID":
                            biletId = deger;
                            break;
                        case "Yolcu":
                            int parAc = deger.LastIndexOf('(');
                            int parKapa = deger.LastIndexOf(')');
                            if (parAc > 0 && parKapa > parAc)
                            {
                                yolcu = deger.Substring(0, parAc).Trim();
                                tc = deger.Substring(parAc + 1, parKapa - parAc - 1).Trim();
                            }
                            else
                            {
                                yolcu = deger;
                            }
                            break;
                        case "Sefer":
                            sefer = deger.Replace(" ? ", " → ");
                            break;
                        case "Koltuk":
                            koltuk = deger;
                            break;
                        case "Tutar":
                            odenen = TutarAyristir(deger);
                            kesinti = 0m;
                            iade = odenen;
                            if (string.IsNullOrWhiteSpace(aciklama))
                                aciklama = "Standart tam iade (eski kayıt)";
                            break;
                        case "Ödenen":
                            odenen = TutarAyristir(deger);
                            break;
                        case "Kesinti":
                            kesinti = TutarAyristir(deger);
                            break;
                        case "İade":
                            iade = TutarAyristir(deger);
                            break;
                        case "Not":
                            aciklama = deger;
                            break;
                    }
                }

                if (string.IsNullOrEmpty(biletId) && string.IsNullOrEmpty(yolcu))
                {
                    aciklama = satir.Trim();
                }

                dt.Rows.Add(tarihSaat, biletId, yolcu, tc, sefer, koltuk, odenen, kesinti, iade, aciklama);
                odenenListe.Add(new Fiyat(odenen));
                kesintiListe.Add(new Fiyat(kesinti));
                iadeListe.Add(new Fiyat(iade));
            }

            toplamOdenen = Fiyat.TopluTopla(odenenListe);
            toplamKesinti = Fiyat.TopluTopla(kesintiListe);
            toplamIade = Fiyat.TopluTopla(iadeListe);
            return dt;
        }

        private decimal TutarAyristir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return 0m;

            string temiz = metin.Replace("₺", "").Replace("TL", "").Trim();
            if (decimal.TryParse(temiz, NumberStyles.Number, new CultureInfo("tr-TR"), out decimal trDeger))
                return trDeger;
            if (decimal.TryParse(temiz, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal invDeger))
                return invDeger;

            return 0m;
        }

        private void LogPenceresiniGoster(DataTable dtLog, string logYolu, Fiyat toplamOdenen, Fiyat toplamKesinti, Fiyat toplamIade)
        {
            using (Form logForm = new Form())
            {
                logForm.Text = "Bilet İptal Logları";
                logForm.ClientSize = new Size(1080, 500);
                logForm.MinimumSize = new Size(880, 380);
                logForm.StartPosition = FormStartPosition.CenterParent;
                logForm.BackColor = Color.White;
                logForm.Font = new Font("Segoe UI", 9.5F);

                Panel pnlUst = new Panel
                {
                    BackColor = Color.FromArgb(30, 41, 59),
                    Dock = DockStyle.Top,
                    Height = 62
                };

                Label lblBaslik = new Label
                {
                    Text = "Bilet İptal Log Kayıtları",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(18, 9)
                };

                Label lblDosya = new Label
                {
                    Text = "Kaynak dosya: iptal_loglari.txt  (Turuncu satırlar kesintili iptalleri gösterir)",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    AutoSize = true,
                    Location = new Point(18, 36)
                };

                pnlUst.Controls.Add(lblBaslik);
                pnlUst.Controls.Add(lblDosya);

                Panel pnlAlt = new Panel
                {
                    BackColor = Color.FromArgb(241, 245, 249),
                    Dock = DockStyle.Bottom,
                    Height = 82
                };

                Label lblOzet = new Label
                {
                    Text = $"Toplam İptal: {dtLog.Rows.Count}   |   Toplam Ödenen: {toplamOdenen}   |   Toplam Kesinti: {toplamKesinti}   |   Toplam İade: {toplamIade}",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    AutoSize = true,
                    Location = new Point(18, 10)
                };

                Button btnDosyaAc = new Button
                {
                    Text = "Log Dosyasını Aç (.txt)",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(71, 85, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(18, 39),
                    Size = new Size(210, 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                    Cursor = Cursors.Hand
                };
                btnDosyaAc.FlatAppearance.BorderSize = 0;
                btnDosyaAc.Click += (s, ev) =>
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo("notepad.exe", $"\"{logYolu}\"") { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        HataYoneticisi.HataGoster(ex, "Log dosyasını açma", logForm);
                    }
                };

                Button btnKapat = new Button
                {
                    Text = "Kapat",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(30, 41, 59),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(922, 39),
                    Size = new Size(140, 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Cursor = Cursors.Hand
                };
                btnKapat.FlatAppearance.BorderSize = 0;
                btnKapat.Click += (s, ev) => logForm.Close();

                pnlAlt.Controls.Add(lblOzet);
                pnlAlt.Controls.Add(btnDosyaAc);
                pnlAlt.Controls.Add(btnKapat);

                DataGridView dgvLog = new DataGridView
                {
                    DataSource = dtLog,
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                    GridColor = Color.FromArgb(226, 232, 240),
                    EnableHeadersVisualStyles = false,
                    ColumnHeadersHeight = 36,
                    ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                    Font = new Font("Segoe UI", 9F)
                };

                dgvLog.RowTemplate.Height = 30;
                dgvLog.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
                dgvLog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
                dgvLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                dgvLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(59, 130, 246);
                dgvLog.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvLog.DataBindingComplete += (s, ev) =>
                {
                    if (dgvLog.Columns["Tarih / Saat"] != null)
                        dgvLog.Columns["Tarih / Saat"].FillWeight = 120;

                    string[] ortaliSutunlar = { "Bilet ID", "Koltuk" };
                    foreach (string sutun in ortaliSutunlar)
                    {
                        if (dgvLog.Columns[sutun] != null)
                        {
                            dgvLog.Columns[sutun].FillWeight = sutun == "Bilet ID" ? 55 : 52;
                            dgvLog.Columns[sutun].SortMode = DataGridViewColumnSortMode.NotSortable;
                            dgvLog.Columns[sutun].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            dgvLog.Columns[sutun].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        }
                    }

                    if (dgvLog.Columns["Yolcu"] != null) dgvLog.Columns["Yolcu"].FillWeight = 125;
                    if (dgvLog.Columns["T.C. No"] != null) dgvLog.Columns["T.C. No"].FillWeight = 95;
                    if (dgvLog.Columns["Sefer"] != null) dgvLog.Columns["Sefer"].FillWeight = 120;

                    string[] tutarSutunlari = { "Ödenen", "Kesinti", "İade" };
                    foreach (string sutun in tutarSutunlari)
                    {
                        if (dgvLog.Columns[sutun] != null)
                        {
                            dgvLog.Columns[sutun].FillWeight = 86;
                            dgvLog.Columns[sutun].SortMode = DataGridViewColumnSortMode.NotSortable;
                            dgvLog.Columns[sutun].DefaultCellStyle.Format = "#,##0.00 '₺'";
                            dgvLog.Columns[sutun].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgvLog.Columns[sutun].DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
                            dgvLog.Columns[sutun].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgvLog.Columns[sutun].HeaderCell.Style.Padding = new Padding(0, 0, 14, 0);
                        }
                    }

                    if (dgvLog.Columns["Açıklama"] != null)
                    {
                        dgvLog.Columns["Açıklama"].FillWeight = 150;
                        dgvLog.Columns["Açıklama"].DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
                        dgvLog.Columns["Açıklama"].HeaderCell.Style.Padding = new Padding(10, 0, 0, 0);
                    }

                    foreach (DataGridViewRow row in dgvLog.Rows)
                    {
                        if (row.Cells["Kesinti"].Value != null &&
                            row.Cells["Kesinti"].Value != DBNull.Value &&
                            Convert.ToDecimal(row.Cells["Kesinti"].Value) > 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                            row.Cells["Kesinti"].Style.ForeColor = Color.FromArgb(194, 65, 12);
                            row.Cells["Kesinti"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        }
                    }
                };

                logForm.Controls.Add(dgvLog);
                logForm.Controls.Add(pnlAlt);
                logForm.Controls.Add(pnlUst);
                logForm.ShowDialog(this);
            }
        }
    }
}

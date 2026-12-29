using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using OtobusBiletSistemi.Models;

namespace OtobusBiletSistemi.DataAccess
{
    /// <summary>
    /// Uygulama genelindeki istisnaları Türkçe kullanıcı mesajına çevirir ve teknik detayı <c>hata_loglari.txt</c> dosyasına yazar.
    /// </summary>
    public static class HataYoneticisi
    {
        public static string HataLogDosyaYolu
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hata_loglari.txt"); }
        }

        /// <summary>
        /// Oluşan istisnayı loglar ve türüne uygun uyarı/hata penceresi gösterir.
        /// </summary>
        public static void HataGoster(Exception ex, string islemAdi, IWin32Window sahip = null)
        {
            if (ex == null)
                return;

            LogDosyasinaYaz(ex, islemAdi);

            MessageBoxIcon ikon;
            string baslik;
            string mesaj = KullaniciMesajiOlustur(ex, islemAdi, out baslik, out ikon);

            if (sahip != null)
                MessageBox.Show(sahip, mesaj, baslik, MessageBoxButtons.OK, ikon);
            else
                MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, ikon);
        }

        private static string KullaniciMesajiOlustur(Exception ex, string islemAdi, out string baslik, out MessageBoxIcon ikon)
        {
            if (ex is KoltukDoluException)
            {
                baslik = "Koltuk Dolu";
                ikon = MessageBoxIcon.Warning;
                return ex.Message;
            }

            if (ex is SqlException sqlEx)
            {
                baslik = "Veritabanı Hatası";
                ikon = MessageBoxIcon.Error;
                return $"{islemAdi} sırasında veritabanı hatası oluştu:\n\n{SqlHataMesajiGetir(sqlEx)}\n\n(Ayrıntılar hata_loglari.txt dosyasına kaydedildi.)";
            }

            if (ex is IOException || ex is UnauthorizedAccessException)
            {
                baslik = "Dosya Erişim Hatası";
                ikon = MessageBoxIcon.Error;
                return $"{islemAdi} sırasında dosyaya erişilemedi.\nDosyanın başka bir programda açık olmadığından ve yazma izniniz olduğundan emin olun.\n\nAyrıntı: {ex.Message}";
            }

            if (ex is InvalidOperationException || ex is FormatException)
            {
                baslik = "Geçersiz İşlem / Veri";
                ikon = MessageBoxIcon.Warning;
                return $"{islemAdi} tamamlanamadı:\n\n{ex.Message}";
            }

            baslik = "Beklenmeyen Hata";
            ikon = MessageBoxIcon.Error;
            return $"{islemAdi} sırasında beklenmeyen bir hata oluştu.\nLütfen işlemi tekrar deneyin; sorun sürerse hata_loglari.txt dosyasını kontrol edin.";
        }

        private static string SqlHataMesajiGetir(SqlException sqlEx)
        {
            switch (sqlEx.Number)
            {
                case -1:
                case 2:
                case 53:
                case 10060:
                case 10061:
                    return "SQL Server / LocalDB bağlantısı kurulamadı. Veritabanı servisinin çalıştığını kontrol edin.";
                case -2:
                    return "Veritabanı işlemi zaman aşımına uğradı. Lütfen tekrar deneyin.";
                case 208:
                    return "Gerekli veritabanı tablosu bulunamadı.";
                case 547:
                    return "Bu kayıt başka tablolarla ilişkili olduğu için işlem gerçekleştirilemedi.";
                case 2601:
                case 2627:
                    return "Aynı bilgilere sahip bir kayıt zaten mevcut.";
                case 4060:
                    return "OtobusBiletDB veritabanı açılamadı.";
                default:
                    return sqlEx.Message;
            }
        }

        private static void LogDosyasinaYaz(Exception ex, string islemAdi)
        {
            try
            {
                using (StreamWriter yazici = new StreamWriter(HataLogDosyaYolu, append: true, encoding: Encoding.UTF8))
                {
                    yazici.WriteLine($"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] İŞLEM: {islemAdi} | TÜR: {ex.GetType().Name} | MESAJ: {ex.Message}");
                    if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                    {
                        yazici.WriteLine($"  DETAY: {ex.StackTrace.Replace(Environment.NewLine, " ")}");
                    }
                    yazici.WriteLine();
                }
            }
            catch
            {
                // Log yazma hatası uygulamanın çalışmasını kesmesin
            }
        }
    }
}

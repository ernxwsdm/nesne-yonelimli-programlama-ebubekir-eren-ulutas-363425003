using System;
using System.IO;
using System.Text;

namespace OtobusBiletSistemi.DataAccess
{
    /// <summary>
    /// İptal edilen biletlerin özetini <c>iptal_loglari.txt</c> dosyasına yazar.
    /// Dosya kaynağını deterministik serbest bırakmak için <see cref="IDisposable"/> ve yıkıcı desenini uygular.
    /// </summary>
    public class BiletIptalLogger : IDisposable
    {
        private StreamWriter _yazici;
        private bool _disposed = false;

        public string LogDosyaYolu { get; private set; }

        public BiletIptalLogger()
        {
            LogDosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "iptal_loglari.txt");
            _yazici = new StreamWriter(LogDosyaYolu, append: true, encoding: Encoding.UTF8);
        }

        /// <summary>
        /// İptal kaydını tarih, yolcu, güzergâh, kesinti ve iade tutarlarıyla tek satır halinde log dosyasına ekler.
        /// </summary>
        /// <exception cref="ObjectDisposedException">Nesne Dispose edildikten sonra çağrılırsa fırlatılır.</exception>
        public void IptalLoguYaz(
            int biletId,
            string yolcuAd,
            string tc,
            string guzergah,
            int koltukNo,
            decimal odenenTutar,
            decimal kesintiTutari = 0,
            string aciklama = "")
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(BiletIptalLogger));

            decimal iadeTutari = odenenTutar - kesintiTutari;
            if (iadeTutari < 0) iadeTutari = 0;

            string ekBilgi = string.IsNullOrWhiteSpace(aciklama) ? "" : $" | Not: {aciklama}";
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] İPTAL | BiletID: {biletId} | Yolcu: {yolcuAd} ({tc}) | Sefer: {guzergah} | Koltuk: {koltukNo} | Ödenen: {odenenTutar:0.00} ₺ | Kesinti: {kesintiTutari:0.00} ₺ | İade: {iadeTutari:0.00} ₺{ekBilgi}";

            _yazici.WriteLine(satir);
            _yazici.Flush();
        }

        /// <summary>
        /// Dosya yazıcısını kapatır ve çöp toplayıcının yıkıcıyı tekrar çağırmasını engeller.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    if (_yazici != null)
                    {
                        _yazici.Close();
                        _yazici.Dispose();
                        _yazici = null;
                    }
                }
                _disposed = true;
            }
        }

        // Yıkıcı (Destructor): Dispose çağrılmazsa GC tarafından kaynakları temizler
        ~BiletIptalLogger()
        {
            Dispose(false);
        }
    }
}

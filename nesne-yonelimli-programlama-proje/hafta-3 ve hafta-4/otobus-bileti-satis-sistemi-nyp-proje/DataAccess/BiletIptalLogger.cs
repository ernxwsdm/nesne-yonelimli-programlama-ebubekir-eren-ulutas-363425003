using System;
using System.IO;
using System.Text;

namespace OtobusBiletSistemi.DataAccess
{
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

        public void IptalLoguYaz(int biletId, string yolcuAd, string tc, string guzergah, int koltukNo, decimal iadeTutari)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(BiletIptalLogger));

            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] İPTAL | BiletID: {biletId} | Yolcu: {yolcuAd} ({tc}) | Sefer: {guzergah} | Koltuk: {koltukNo} | Tutar: {iadeTutari:0.00} ₺";
            _yazici.WriteLine(satir);
            _yazici.Flush();
        }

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

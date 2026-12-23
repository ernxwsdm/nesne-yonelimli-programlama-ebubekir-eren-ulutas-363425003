using System;
using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    public class Kisi
    {
        private int _id;
        private string _adSoyad;
        private string _telefon;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Ad Soyad en az 3 karakter olmalıdır.");
                _adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 10)
                    throw new ArgumentException("Geçerli bir telefon numarası giriniz (en az 10 karakter).");
                _telefon = value.Trim();
            }
        }

        public Kisi()
        {
            Debug.WriteLine("[DEBUG] Kisi nesnesi (parametresiz) oluşturuldu.");
        }

        public Kisi(string adSoyad, string telefon) : this()
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
        }

        public virtual string BilgiGetir()
        {
            return $"{AdSoyad} ({Telefon})";
        }

        // Eğitim amaçlı finalizer (Destructor)
        // NOT: C# dilinde finalizer'ın Garbage Collector tarafından ne zaman çalıştırılacağı garanti edilmez.
        // Gerçek uygulamalarda veritabanı bağlantısı gibi kaynaklar için using / IDisposable tercih edilir.
        ~Kisi()
        {
            Debug.WriteLine($"[DEBUG] Kisi nesnesi ({_adSoyad}) bellekten temizleniyor.");
        }
    }
}

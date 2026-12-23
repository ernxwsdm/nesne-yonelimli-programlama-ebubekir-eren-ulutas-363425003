using System;
using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    public class Cihaz : IBakimYapilabilir
    {
        private int _id;
        private int _musteriId;
        private string _marka;
        private string _model;
        private string _seriNo;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public int MusteriId
        {
            get => _musteriId;
            set => _musteriId = value;
        }

        public string Marka
        {
            get => _marka;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş bırakılamaz.");
                _marka = value.Trim();
            }
        }

        public string Model
        {
            get => _model;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş bırakılamaz.");
                _model = value.Trim();
            }
        }

        // Veri gizleme: SeriNo dışarıdan doğrudan değiştirilemez
        public string SeriNo
        {
            get => _seriNo;
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5)
                    throw new ArgumentException("Seri numarası en az 5 karakter olmalıdır.");
                _seriNo = value.Trim().ToUpper();
            }
        }

        public Cihaz()
        {
            Debug.WriteLine("[DEBUG] Cihaz nesnesi oluşturuldu.");
        }

        public Cihaz(int musteriId, string marka, string model, string seriNo) : this()
        {
            MusteriId = musteriId;
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
        }

        public virtual string BilgiGetir()
        {
            return $"{Marka} {Model} (Seri No: {SeriNo})";
        }

        public virtual string BakimNotuOlustur()
        {
            return $"{BilgiGetir()} için standart teknik bakım prosedürü uygulandı.";
        }
    }
}

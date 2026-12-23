using System;

namespace TeknikServisTakip.Models
{
    public class IsEmri
    {
        private string _arizaAciklamasi;
        private decimal _tahminiUcret;

        public int Id { get; set; }
        public Musteri Musteri { get; set; }
        public Cihaz Cihaz { get; set; }
        public Personel Personel { get; set; }
        public IsEmriDurumu Durum { get; set; }
        public DateTime TeslimTarihi { get; set; }
        public string YapilanIslem { get; set; }

        public string ArizaAciklamasi
        {
            get => _arizaAciklamasi;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 10)
                    throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
                _arizaAciklamasi = value.Trim();
            }
        }

        public decimal TahminiUcret
        {
            get => _tahminiUcret;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Tahmini ücret 0'dan küçük olamaz.");
                _tahminiUcret = value;
            }
        }

        public IsEmri()
        {
            TeslimTarihi = DateTime.Now;
            Durum = IsEmriDurumu.Bekliyor;
        }
    }
}

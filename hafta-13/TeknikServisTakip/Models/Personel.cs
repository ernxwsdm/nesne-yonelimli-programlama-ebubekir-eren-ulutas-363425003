using System;

namespace TeknikServisTakip.Models
{
    public class Personel : Kisi
    {
        private string _personelNo;
        private string _uzmanlik;

        public string PersonelNo
        {
            get => _personelNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Personel numarası boş olamaz.");
                _personelNo = value.Trim();
            }
        }

        public string Uzmanlik
        {
            get => _uzmanlik;
            set => _uzmanlik = value?.Trim() ?? "";
        }

        public Personel() : base() { }

        public Personel(string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public override string BilgiGetir()
        {
            return $"Personel [{PersonelNo}]: {base.BilgiGetir()} - {Uzmanlik}";
        }

        public override string ToString() => $"{AdSoyad} ({Uzmanlik})";
    }
}

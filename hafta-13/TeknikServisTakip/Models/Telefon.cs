using System;

namespace TeknikServisTakip.Models
{
    public class Telefon : Cihaz
    {
        private string _isletimSistemi;

        public string IsletimSistemi
        {
            get => _isletimSistemi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon için İşletim Sistemi bilgisi zorunludur.");
                _isletimSistemi = value.Trim();
            }
        }

        public Telefon() : base() { }

        public Telefon(int musteriId, string marka, string model, string seriNo, string isletimSistemi)
            : base(musteriId, marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public override string BilgiGetir()
        {
            return $"[Telefon] {base.BilgiGetir()} | OS: {IsletimSistemi}";
        }
    }
}

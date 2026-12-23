using System;

namespace TeknikServisTakip.Models
{
    public class Bilgisayar : Cihaz
    {
        private string _ram;
        private string _islemci;

        public string Ram
        {
            get => _ram;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Bilgisayar için RAM bilgisi zorunludur.");
                _ram = value.Trim();
            }
        }

        public string Islemci
        {
            get => _islemci;
            set => _islemci = value?.Trim() ?? "";
        }

        public Bilgisayar() : base() { }

        public Bilgisayar(int musteriId, string marka, string model, string seriNo, string ram, string islemci)
            : base(musteriId, marka, model, seriNo)
        {
            Ram = ram;
            Islemci = islemci;
        }

        public override string BilgiGetir()
        {
            return $"[Bilgisayar] {base.BilgiGetir()} | RAM: {Ram}, CPU: {Islemci}";
        }
    }
}

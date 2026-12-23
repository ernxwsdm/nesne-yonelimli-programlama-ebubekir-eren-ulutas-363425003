namespace TeknikServisTakip.Models
{
    public class Musteri : Kisi
    {
        private string _eposta;
        private string _adres;

        public string Eposta
        {
            get => _eposta;
            set => _eposta = value?.Trim() ?? "";
        }

        public string Adres
        {
            get => _adres;
            set => _adres = value?.Trim() ?? "";
        }

        public Musteri() : base() { }

        public Musteri(string adSoyad, string telefon, string eposta, string adres)
            : base(adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = adres;
        }

        public override string BilgiGetir()
        {
            return $"Müşteri: {base.BilgiGetir()} - {Eposta}";
        }

        public override string ToString() => AdSoyad;
    }
}

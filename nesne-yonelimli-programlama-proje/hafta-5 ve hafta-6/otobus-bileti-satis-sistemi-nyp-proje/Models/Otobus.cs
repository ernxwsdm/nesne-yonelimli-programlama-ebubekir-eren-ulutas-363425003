namespace OtobusBiletSistemi.Models
{
    public class Otobus
    {
        public int OtobusID { get; set; }
        public string Plaka { get; set; }
        public string Model { get; set; }
        public int KoltukSayisi { get; set; }
        public string DuzenTipi { get; set; }

        public override string ToString()
        {
            return $"{Plaka} - {Model} ({DuzenTipi})";
        }
    }
}

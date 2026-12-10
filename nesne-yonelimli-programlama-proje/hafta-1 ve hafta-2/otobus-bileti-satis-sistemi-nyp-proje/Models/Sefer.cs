using System;

namespace OtobusBiletSistemi.Models
{
    public class Sefer
    {
        public int SeferID { get; set; }
        public int OtobusID { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal TabanFiyat { get; set; }
        public int BosKoltukSayisi { get; set; }
    }
}

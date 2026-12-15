using System;

namespace OtobusBiletSistemi.Models
{
    public class KoltukDoluException : Exception
    {
        public int KoltukNo { get; }

        public KoltukDoluException(int koltukNo)
            : base($"{koltukNo} numaralı koltuk zaten dolu!")
        {
            KoltukNo = koltukNo;
        }
    }
}
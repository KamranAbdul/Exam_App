using System.ComponentModel.DataAnnotations;

namespace ImtahanApp.Models
{
    public class Ders
    {
        public string DersKodu { get; set; }
        public string DersAdi { get; set; }

        [Range(1, 12, ErrorMessage = "Sinif 1 ilə 12 arasında olmalıdır.")]
        public int Sinif { get; set; }

        public string MuellimAdi { get; set; }
        public string MuellimSoyadi { get; set; }
    }
}
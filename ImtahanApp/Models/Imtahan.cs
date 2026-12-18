namespace ImtahanApp.Models
{
    public class Imtahan
    {
        public string DersKodu { get; set; }
        public int SagirdNomresi { get; set; }
        public DateTime ImtahanTarixi { get; set; }
        public int Qiymeti { get; set; }

        public Ders? Ders { get; set; }
        public Sagird? Sagird { get; set; }
    }
}

namespace ImtahanApp.DTOs;

public class ImtahanResponseDto
{
    public string DersKodu { get; set; }
    public int SagirdNomresi { get; set; }
    public DateTime ImtahanTarixi { get; set; }
    public int Qiymeti { get; set; }

    public string DersAdi { get; set; }
    public string MuellimAdi { get; set; }
    public string MuellimSoyadi { get; set; }

    public string SagirdAdi { get; set; }
    public string SagirdSoyadi { get; set; }
}
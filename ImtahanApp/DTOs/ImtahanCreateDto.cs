using System.ComponentModel.DataAnnotations;

namespace ImtahanApp.DTOs;

public class ImtahanCreateDto
{
    [Required(ErrorMessage = "Ders kodu mutleq daxil edilmelidir.")]
    [StringLength(3, MinimumLength = 3,
        ErrorMessage = "Ders kodu 3 simvoldan ibaret olmalidir.")]
    public string DersKodu { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Sagird nomresi musbet olmalidir.")]
    public int SagirdNomresi { get; set; }

    [Required]
    public DateTime ImtahanTarixi { get; set; }

    [Range(1, 5,
        ErrorMessage = "Qiymet 1 ile 5 arasinda olmalidir.")]
    public int Qiymeti { get; set; }
}
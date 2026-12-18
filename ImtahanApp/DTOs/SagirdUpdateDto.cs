using System.ComponentModel.DataAnnotations;

namespace ImtahanApp.DTOs;

public class SagirdUpdateDto
{
    [Required]
    [StringLength(30)]
    public string Adi { get; set; }

    [Required]
    [StringLength(30)]
    public string Soyadi { get; set; }

    [Range(1, 12)]
    public int Sinif { get; set; }
}
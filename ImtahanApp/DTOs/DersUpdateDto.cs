using System.ComponentModel.DataAnnotations;

namespace ImtahanApp.DTOs;

public class DersUpdateDto
{
    [Required]
    [StringLength(30)]
    public string DersAdi { get; set; }

    [Range(1, 12)]
    public int Sinif { get; set; }

    [Required]
    [StringLength(20)]
    public string MuellimAdi { get; set; }

    [Required]
    [StringLength(20)]
    public string MuellimSoyadi { get; set; }
}
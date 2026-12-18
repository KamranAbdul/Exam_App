using System.ComponentModel.DataAnnotations;

namespace ImtahanApp.DTOs;

public class ImtahanUpdateDto
{
    [Range(1, 5, ErrorMessage = "Qiymet 1 ile 5 arasinda olmalidir.")]
    public int Qiymeti { get; set; }
}
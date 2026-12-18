using ImtahanApp.DTOs;
using ImtahanApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ImtahanApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImtahanlarController : ControllerBase
{
    private readonly ImtahanlarService _imtahanlarService;

    public ImtahanlarController(ImtahanlarService imtahanlarService)
    {
        _imtahanlarService = imtahanlarService;
    }

    /// <summary>
    /// Butun imtahanlari siyahi seklinde qaytarir.
    /// </summary>
    // GET ALL
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var imtahanlar = await _imtahanlarService.GetAllAsync();

        var response = imtahanlar.Select(x => new ImtahanResponseDto
        {
            DersKodu = x.DersKodu,
            SagirdNomresi = x.SagirdNomresi,
            ImtahanTarixi = x.ImtahanTarixi,
            Qiymeti = x.Qiymeti,
            DersAdi = x.Ders?.DersAdi,
            MuellimAdi = x.Ders?.MuellimAdi,
            MuellimSoyadi = x.Ders?.MuellimSoyadi,
            SagirdAdi = x.Sagird?.Adi,
            SagirdSoyadi = x.Sagird?.Soyadi
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Ders kodu, sagird nomresi ve imtahan tarixinə esasen imtahan melumatlarini qaytarir.
    /// </summary>
    /// <param name="dersKodu">Dersin kodu</param>
    /// <param name="sagirdNomresi">Sagirdin nomresi</param>
    /// <param name="imtahanTarixi">Imtahanin tarixi</param>
    // GET BY ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{dersKodu}/{sagirdNomresi}/{imtahanTarixi}")]
    public async Task<IActionResult> GetById(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi)
    {
        var imtahan = await _imtahanlarService.GetByIdAsync(
            dersKodu, sagirdNomresi, imtahanTarixi);

        if (imtahan == null)
            return NotFound("Imtahan tapilmadi.");

        var response = new ImtahanResponseDto
        {
            DersKodu = imtahan.DersKodu,
            SagirdNomresi = imtahan.SagirdNomresi,
            ImtahanTarixi = imtahan.ImtahanTarixi,
            Qiymeti = imtahan.Qiymeti,
            DersAdi = imtahan.Ders?.DersAdi,
            MuellimAdi = imtahan.Ders?.MuellimAdi,
            MuellimSoyadi = imtahan.Ders?.MuellimSoyadi,
            SagirdAdi = imtahan.Sagird?.Adi,
            SagirdSoyadi = imtahan.Sagird?.Soyadi
        };

        return Ok(response);
    }

    /// <summary>
    /// Yeni imtahan yaradir.
    /// </summary>
    /// <param name="dto">Yaradilan imtahanin melumatlari</param>
    /// <returns>Yaradilan imtahanin melumatlari</returns>
    // POST
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<IActionResult> Create(ImtahanCreateDto dto)
    {
        if (dto.ImtahanTarixi == default)
            return BadRequest("Imtahan tarixi daxil edilmelidir.");

        var imtahan = await _imtahanlarService.CreateAsync(dto);

        var response = new ImtahanResponseDto
        {
            DersKodu = imtahan.DersKodu,
            SagirdNomresi = imtahan.SagirdNomresi,
            ImtahanTarixi = imtahan.ImtahanTarixi,
            Qiymeti = imtahan.Qiymeti,
            DersAdi = imtahan.Ders?.DersAdi,
            MuellimAdi = imtahan.Ders?.MuellimAdi,
            MuellimSoyadi = imtahan.Ders?.MuellimSoyadi,
            SagirdAdi = imtahan.Sagird?.Adi,
            SagirdSoyadi = imtahan.Sagird?.Soyadi
        };

        return CreatedAtAction(
    nameof(GetById),
    new
    {
        dersKodu = imtahan.DersKodu,
        sagirdNomresi = imtahan.SagirdNomresi,
        imtahanTarixi = imtahan.ImtahanTarixi.ToString("yyyy-MM-dd")
    },
    response
);
    }

    /// <summary>
    /// Movcud imtahanin qiymetini yenileyir.
    /// </summary>
    /// <param name="dersKodu">Dersin kodu</param>
    /// <param name="sagirdNomresi">Sagirdin nomresi</param>
    /// <param name="imtahanTarixi">Imtahanin tarixi</param>
    /// <param name="dto">Yeni qiymet melumati</param>
    /// <returns>Yenilenmis imtahan melumatlari</returns>
    // PUT
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{dersKodu}/{sagirdNomresi}/{imtahanTarixi}")]
    public async Task<IActionResult> Update(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi,
        ImtahanUpdateDto dto)
    {
        var imtahan = await _imtahanlarService.UpdateAsync(
            dersKodu, sagirdNomresi, imtahanTarixi, dto);

        if (imtahan == null)
            return NotFound("Imtahan tapilmadi.");

        var response = new ImtahanResponseDto
        {
            DersKodu = imtahan.DersKodu,
            SagirdNomresi = imtahan.SagirdNomresi,
            ImtahanTarixi = imtahan.ImtahanTarixi,
            Qiymeti = imtahan.Qiymeti,
            DersAdi = imtahan.Ders?.DersAdi,
            MuellimAdi = imtahan.Ders?.MuellimAdi,
            MuellimSoyadi = imtahan.Ders?.MuellimSoyadi,
            SagirdAdi = imtahan.Sagird?.Adi,
            SagirdSoyadi = imtahan.Sagird?.Soyadi
        };

        return Ok(response);
    }

    /// <summary>
    /// Verilmis acar melumatlarina esasen imtahani silir.
    /// </summary>
    /// <param name="dersKodu">Dersin kodu</param>
    /// <param name="sagirdNomresi">Sagirdin nomresi</param>
    /// <param name="imtahanTarixi">Imtahanin tarixi</param>
    /// <returns>Silinmis imtahan melumatlari</returns>
    // DELETE
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{dersKodu}/{sagirdNomresi}/{imtahanTarixi}")]
    public async Task<IActionResult> Delete(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi)
    {
        var imtahan = await _imtahanlarService.DeleteAsync(
            dersKodu, sagirdNomresi, imtahanTarixi);

        if (imtahan == null)
            return NotFound("Imtahan tapilmadi.");

        var response = new ImtahanResponseDto
        {
            DersKodu = imtahan.DersKodu,
            SagirdNomresi = imtahan.SagirdNomresi,
            ImtahanTarixi = imtahan.ImtahanTarixi,
            Qiymeti = imtahan.Qiymeti,
            DersAdi = imtahan.Ders?.DersAdi,
            MuellimAdi = imtahan.Ders?.MuellimAdi,
            MuellimSoyadi = imtahan.Ders?.MuellimSoyadi,
            SagirdAdi = imtahan.Sagird?.Adi,
            SagirdSoyadi = imtahan.Sagird?.Soyadi
        };

        return Ok(response);
    }
}
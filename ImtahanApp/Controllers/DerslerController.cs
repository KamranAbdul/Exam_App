using ImtahanApp.DTOs;
using ImtahanApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ImtahanApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DerslerController : ControllerBase
{
    private readonly DerslerService _derslerService;

    public DerslerController(DerslerService derslerService)
    {
        _derslerService = derslerService;
    }

    /// <summary>
    /// Butun dersleri siyahi seklinde qaytarir.
    /// </summary>
    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var dersler = await _derslerService.GetAllAsync();

        var response = dersler.Select(x => new DersResponseDto
        {
            DersKodu = x.DersKodu,
            DersAdi = x.DersAdi,
            Sinif = x.Sinif,
            MuellimAdi = x.MuellimAdi,
            MuellimSoyadi = x.MuellimSoyadi
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Verilmis ders koduna esasen ders melumatlarini qaytarir.
    /// </summary>
    /// <param name="id">Dersin kodu</param>
    // GET BY ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var ders = await _derslerService.GetByIdAsync(id);

        if (ders == null)
            return NotFound("Ders tapilmadi.");

        var response = new DersResponseDto
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Sinif = ders.Sinif,
            MuellimAdi = ders.MuellimAdi,
            MuellimSoyadi = ders.MuellimSoyadi
        };

        return Ok(response);
    }

    /// <summary>
    /// Yeni ders yaradir.
    /// </summary>
    /// <param name="dto">Yaradilan dersin melumatlari</param>
    /// <returns>Yaradilan dersin melumatlari</returns>
    // POST
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<IActionResult> Create(DersCreateDto dto)
    {
        var ders = await _derslerService.CreateAsync(dto);

        var response = new DersResponseDto
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Sinif = ders.Sinif,
            MuellimAdi = ders.MuellimAdi,
            MuellimSoyadi = ders.MuellimSoyadi
        };

        return CreatedAtAction(
    nameof(GetById),
    new { id = ders.DersKodu },
    response
);
    }

    /// <summary>
    /// Movcud dersin melumatlarini yenileyir.
    /// </summary>
    /// <param name="id">Yenilenecek dersin kodu</param>
    /// <param name="dto">Dersin yeni melumatlari</param>
    /// <returns>Yenilenmis dersin melumatlari</returns>
    // PUT
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, DersUpdateDto dto)
    {
        var ders = await _derslerService.UpdateAsync(id, dto);

        if (ders == null)
            return NotFound("Ders tapilmadi.");

        var response = new DersResponseDto
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Sinif = ders.Sinif,
            MuellimAdi = ders.MuellimAdi,
            MuellimSoyadi = ders.MuellimSoyadi
        };

        return Ok(response);
    }

    /// <summary>
    /// Verilmis ders koduna esasen dersi silir.
    /// </summary>
    /// <param name="id">Silinecek dersin kodu</param>
    /// <returns>Silinmis dersin melumatlari</returns>
    // DELETE
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ders = await _derslerService.DeleteAsync(id);

        if (ders == null)
            return NotFound("Ders tapilmadi.");

        var response = new DersResponseDto
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Sinif = ders.Sinif,
            MuellimAdi = ders.MuellimAdi,
            MuellimSoyadi = ders.MuellimSoyadi
        };

        return Ok(response);
    }

    // TEST EXCEPTION MIDDLEWARE
   /* [HttpGet("test-error")]
    public IActionResult TestError()
    {
        throw new Exception("Test xetasi");
    }*/
}
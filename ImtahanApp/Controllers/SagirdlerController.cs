using ImtahanApp.DTOs;
using ImtahanApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ImtahanApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SagirdlerController : ControllerBase
{
    private readonly SagirdlerService _sagirdlerService;

    public SagirdlerController(SagirdlerService sagirdlerService)
    {
        _sagirdlerService = sagirdlerService;
    }

    /// <summary>
    /// Butun sagirdleri siyahi seklinde qaytarir.
    /// </summary>
    // GET ALL
    [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sagirdler = await _sagirdlerService.GetAllAsync();

        var response = sagirdler.Select(x => new SagirdResponseDto
        {
            Nomresi = x.Nomresi,
            Adi = x.Adi,
            Soyadi = x.Soyadi,
            Sinif = x.Sinif
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Verilmis nomreye esasen sagird melumatlarini qaytarir.
    /// </summary>
    /// <param name="id">Sagirdin nomresi</param>
    // GET BY ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sagird = await _sagirdlerService.GetByIdAsync(id);

        if (sagird == null)
            return NotFound("Sagird tapilmadi.");

        var response = new SagirdResponseDto
        {
            Nomresi = sagird.Nomresi,
            Adi = sagird.Adi,
            Soyadi = sagird.Soyadi,
            Sinif = sagird.Sinif
        };

        return Ok(response);
    }

    /// <summary>
    /// Yeni sagird yaradir.
    /// </summary>
    /// <param name="dto">Yaradilan sagirdin melumatlari</param>
    /// <returns>Yaradilan sagirdin melumatlari</returns>
    // POST
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<IActionResult> Create(SagirdCreateDto dto)
    {
        var sagird = await _sagirdlerService.CreateAsync(dto);

        var response = new SagirdResponseDto
        {
            Nomresi = sagird.Nomresi,
            Adi = sagird.Adi,
            Soyadi = sagird.Soyadi,
            Sinif = sagird.Sinif
        };

        return CreatedAtAction(
    nameof(GetById),
    new { id = sagird.Nomresi },
    response
);
    }

    /// <summary>
    /// Movcud sagirdin melumatlarini yenileyir.
    /// </summary>
    /// <param name="id">Yenilenecek sagirdin nomresi</param>
    /// <param name="dto">Sagirdin yeni melumatlari</param>
    /// <returns>Yenilenmis sagirdin melumatlari</returns>
    // PUT
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SagirdUpdateDto dto)
    {
        var sagird = await _sagirdlerService.UpdateAsync(id, dto);

        if (sagird == null)
            return NotFound("Sagird tapilmadi.");

        var response = new SagirdResponseDto
        {
            Nomresi = sagird.Nomresi,
            Adi = sagird.Adi,
            Soyadi = sagird.Soyadi,
            Sinif = sagird.Sinif
        };

        return Ok(response);
    }

    /// <summary>
    /// Verilmis nomreye esasen sagirdi silir.
    /// </summary>
    /// <param name="id">Silinecek sagirdin nomresi</param>
    /// <returns>Silinmis sagirdin melumatlari</returns>
    // DELETE
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sagird = await _sagirdlerService.DeleteAsync(id);

        if (sagird == null)
            return NotFound("Sagird tapilmadi.");

        var response = new SagirdResponseDto
        {
            Nomresi = sagird.Nomresi,
            Adi = sagird.Adi,
            Soyadi = sagird.Soyadi,
            Sinif = sagird.Sinif
        };

        return Ok(response);
    }
}
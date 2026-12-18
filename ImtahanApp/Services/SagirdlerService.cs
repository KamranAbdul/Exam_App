using ImtahanApp.Data;
using ImtahanApp.Models;
using ImtahanApp.DTOs;
using Microsoft.EntityFrameworkCore;
using ImtahanApp.Exceptions;


namespace ImtahanApp.Services;

public class SagirdlerService
{
    private readonly ApplicationDbContext _context;

    public SagirdlerService(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<Sagird>> GetAllAsync()
    {
        return await _context.Sagirdler.ToListAsync();
    }

    // GET BY ID
    public async Task<Sagird?> GetByIdAsync(int id)
    {
        return await _context.Sagirdler
            .FirstOrDefaultAsync(x => x.Nomresi == id);
    }

    // POST
    public async Task<Sagird> CreateAsync(SagirdCreateDto dto)
    {
        // Sagird nomresi artiq movcuddurmu?
        var sagirdVar = await _context.Sagirdler
            .AnyAsync(x => x.Nomresi == dto.Nomresi);

        if (sagirdVar)
            throw new BusinessException(
                "Bu sagird nomresi artiq movcuddur.", 409);

        var sagird = new Sagird
        {
            Nomresi = dto.Nomresi,
            Adi = dto.Adi,
            Soyadi = dto.Soyadi,
            Sinif = dto.Sinif
        };

        _context.Sagirdler.Add(sagird);
        await _context.SaveChangesAsync();

        return sagird;
    }

    // PUT
    public async Task<Sagird?> UpdateAsync(int id, SagirdUpdateDto dto)
    {
        var sagird = await GetByIdAsync(id);

        if (sagird == null)
            return null;

        sagird.Adi = dto.Adi;
        sagird.Soyadi = dto.Soyadi;
        sagird.Sinif = dto.Sinif;

        await _context.SaveChangesAsync();

        return sagird;
    }

    // DELETE
    public async Task<Sagird?> DeleteAsync(int id)
    {
        var sagird = await GetByIdAsync(id);

        if (sagird == null)
            return null;

        _context.Sagirdler.Remove(sagird);
        await _context.SaveChangesAsync();

        return sagird;
    }
}
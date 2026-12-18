using ImtahanApp.Data;
using ImtahanApp.Models;
using ImtahanApp.DTOs;
using Microsoft.EntityFrameworkCore;
using ImtahanApp.Exceptions;

namespace ImtahanApp.Services;

public class DerslerService
{
    private readonly ApplicationDbContext _context;

    public DerslerService(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<Ders>> GetAllAsync()
    {
        return await _context.Dersler.ToListAsync();
    }

    // GET BY ID
    public async Task<Ders?> GetByIdAsync(string id)
    {
        return await _context.Dersler
            .FirstOrDefaultAsync(x => x.DersKodu == id);
    }

    // POST
    public async Task<Ders> CreateAsync(DersCreateDto dto)
    {
        // Ders kodu artiq movcuddurmu?
        var dersVar = await _context.Dersler
            .AnyAsync(x => x.DersKodu == dto.DersKodu);

        if (dersVar)
            throw new BusinessException(
                "Bu ders kodu artiq movcuddur.", 409);

        var ders = new Ders
        {
            DersKodu = dto.DersKodu,
            DersAdi = dto.DersAdi,
            Sinif = dto.Sinif,
            MuellimAdi = dto.MuellimAdi,
            MuellimSoyadi = dto.MuellimSoyadi
        };

        _context.Dersler.Add(ders);
        await _context.SaveChangesAsync();

        return ders;
    }

    // PUT
    public async Task<Ders?> UpdateAsync(string id, DersUpdateDto dto)
    {
        var ders = await GetByIdAsync(id);

        if (ders == null)
            return null;

        ders.DersAdi = dto.DersAdi;
        ders.Sinif = dto.Sinif;
        ders.MuellimAdi = dto.MuellimAdi;
        ders.MuellimSoyadi = dto.MuellimSoyadi;

        await _context.SaveChangesAsync();

        return ders;
    }

    // DELETE
    public async Task<Ders?> DeleteAsync(string id)
    {
        var ders = await GetByIdAsync(id);

        if (ders == null)
            return null;

        _context.Dersler.Remove(ders);
        await _context.SaveChangesAsync();

        return ders;
    }
}
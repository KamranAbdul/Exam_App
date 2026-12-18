using ImtahanApp.Data;
using ImtahanApp.Models;
using Microsoft.EntityFrameworkCore;
using ImtahanApp.DTOs;
using ImtahanApp.Exceptions;

namespace ImtahanApp.Services;

public class ImtahanlarService
{
    private readonly ApplicationDbContext _context;

    public ImtahanlarService(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<Imtahan>> GetAllAsync()
    {
        return await _context.Imtahanlar
            .Include(x => x.Ders)
            .Include(x => x.Sagird)
            .ToListAsync();
    }

    // GET BY ID (Composite Primary Key)
    public async Task<Imtahan?> GetByIdAsync(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi)
    {
        return await _context.Imtahanlar
            .Include(x => x.Ders)
            .Include(x => x.Sagird)
            .FirstOrDefaultAsync(x =>
                x.DersKodu == dersKodu &&
                x.SagirdNomresi == sagirdNomresi &&
                x.ImtahanTarixi == imtahanTarixi);
    }

    // POST
    public async Task<Imtahan> CreateAsync(ImtahanCreateDto dto)
    {
        // Ders movcuddurmu?
        var dersVar = await _context.Dersler
            .AnyAsync(x => x.DersKodu == dto.DersKodu);

         if (!dersVar)
            throw new BusinessException(
                "Daxil edilen ders kodu movcud deyil.", 404);

        // Sagird movcuddurmu?
        var sagirdVar = await _context.Sagirdler
            .AnyAsync(x => x.Nomresi == dto.SagirdNomresi);

        if (!sagirdVar)
            throw new BusinessException(
                "Daxil edilen sagird nomresi movcud deyil.", 404);
        // Eyni imtahan artiq movcuddurmu?
        var imtahanVar = await _context.Imtahanlar.AnyAsync(x =>
            x.DersKodu == dto.DersKodu &&
            x.SagirdNomresi == dto.SagirdNomresi &&
            x.ImtahanTarixi == dto.ImtahanTarixi);

        if (imtahanVar)
            throw new BusinessException(
                "Bu sagird bu ders uzre hemin tarixde artiq imtahan verib.", 409);

        var imtahan = new Imtahan
        {
            DersKodu = dto.DersKodu,
            SagirdNomresi = dto.SagirdNomresi,
            ImtahanTarixi = dto.ImtahanTarixi,
            Qiymeti = dto.Qiymeti
        };

        _context.Imtahanlar.Add(imtahan);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(
            imtahan.DersKodu,
            imtahan.SagirdNomresi,
            imtahan.ImtahanTarixi
        );
    }

    // PUT
    public async Task<Imtahan?> UpdateAsync(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi,
        ImtahanUpdateDto dto)
    {
        var imtahan = await GetByIdAsync(
            dersKodu,
            sagirdNomresi,
            imtahanTarixi
        );

        if (imtahan == null)
            return null;

        imtahan.Qiymeti = dto.Qiymeti;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(
            dersKodu,
            sagirdNomresi,
            imtahanTarixi
        );
    }

    // DELETE
    public async Task<Imtahan?> DeleteAsync(
        string dersKodu,
        int sagirdNomresi,
        DateTime imtahanTarixi)
    {
        var imtahan = await GetByIdAsync(
            dersKodu,
            sagirdNomresi,
            imtahanTarixi
        );

        if (imtahan == null)
            return null;

        _context.Imtahanlar.Remove(imtahan);

        await _context.SaveChangesAsync();

        return imtahan;
    }
}
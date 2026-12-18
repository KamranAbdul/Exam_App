using Microsoft.EntityFrameworkCore;
using ImtahanApp.Models;

namespace ImtahanApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ders> Dersler { get; set; }
    public DbSet<Sagird> Sagirdler { get; set; }
    public DbSet<Imtahan> Imtahanlar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Dersler
        modelBuilder.Entity<Ders>(entity =>
        {
            entity.ToTable("Dersler");

            entity.HasKey(x => x.DersKodu);

            entity.Property(x => x.DersKodu)
                .HasColumnType("char(3)");

            entity.Property(x => x.DersAdi)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsRequired();

            entity.Property(x => x.Sinif)
                .HasColumnType("tinyint");

            entity.Property(x => x.MuellimAdi)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(x => x.MuellimSoyadi)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        // Sagirdler
        modelBuilder.Entity<Sagird>(entity =>
        {
            entity.ToTable("Sagirdler");

            entity.HasKey(x => x.Nomresi);

            entity.Property(x => x.Adi)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.Property(x => x.Soyadi)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.Property(x => x.Sinif)
                .HasColumnType("tinyint");
        });

        // Imtahanlar
        modelBuilder.Entity<Imtahan>(entity =>
        {
            entity.ToTable("Imtahanlar");

            entity.HasKey(x => new
            {
                x.DersKodu,
                x.SagirdNomresi,
                x.ImtahanTarixi
            });

            entity.Property(x => x.DersKodu)
                .HasColumnType("char(3)");

            entity.Property(x => x.ImtahanTarixi)
                .HasColumnType("date");

            entity.Property(x => x.Qiymeti)
                .HasColumnType("tinyint");

            entity.HasOne(x => x.Ders)
                .WithMany()
                .HasForeignKey(x => x.DersKodu);

            entity.HasOne(x => x.Sagird)
                .WithMany()
                .HasForeignKey(x => x.SagirdNomresi);
        });
    }
}
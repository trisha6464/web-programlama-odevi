using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri => Set<KlinikCalismaSaati>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Uzmanlik> Uzmanliklar => Set<Uzmanlik>();
    public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
    public DbSet<VeterinerUzmanlik> VeterinerUzmanliklar => Set<VeterinerUzmanlik>();
    public DbSet<VeterinerHizmet> VeterinerHizmetler => Set<VeterinerHizmet>();
    public DbSet<MusaitlikSaati> MusaitlikSaatleri => Set<MusaitlikSaati>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.McpAnahtarHash).HasMaxLength(128);
            entity.HasIndex(u => u.McpAnahtarHash);
        });

        builder.Entity<KlinikCalismaSaati>(entity =>
        {
            entity.HasOne(x => x.Klinik)
                .WithMany(k => k.CalismaSaatleri)
                .HasForeignKey(x => x.KlinikId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.KlinikId, x.Gun })
                .IsUnique();
        });

        builder.Entity<Hizmet>(entity =>
        {
            entity.Property(h => h.Ucret)
                .HasConversion<double>();
        });

        builder.Entity<Veteriner>(entity =>
        {
            entity.HasOne(v => v.Klinik)
                .WithMany(k => k.Veterinerler)
                .HasForeignKey(v => v.KlinikId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.ApplicationUser)
                .WithOne(u => u.Veteriner)
                .HasForeignKey<Veteriner>(v => v.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(v => v.ApplicationUserId)
                .IsUnique();
        });

        builder.Entity<VeterinerUzmanlik>(entity =>
        {
            entity.HasKey(vu => new { vu.VeterinerId, vu.UzmanlikId });

            entity.HasOne(vu => vu.Veteriner)
                .WithMany(v => v.VeterinerUzmanliklar)
                .HasForeignKey(vu => vu.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(vu => vu.Uzmanlik)
                .WithMany(u => u.VeterinerUzmanliklar)
                .HasForeignKey(vu => vu.UzmanlikId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<VeterinerHizmet>(entity =>
        {
            entity.HasKey(vh => new { vh.VeterinerId, vh.HizmetId });

            entity.HasOne(vh => vh.Veteriner)
                .WithMany(v => v.VeterinerHizmetler)
                .HasForeignKey(vh => vh.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(vh => vh.Hizmet)
                .WithMany(h => h.VeterinerHizmetler)
                .HasForeignKey(vh => vh.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MusaitlikSaati>(entity =>
        {
            entity.HasOne(m => m.Veteriner)
                .WithMany(v => v.MusaitlikSaatleri)
                .HasForeignKey(m => m.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EvcilHayvan>(entity =>
        {
            entity.HasOne(e => e.Sahip)
                .WithMany(u => u.EvcilHayvanlar)
                .HasForeignKey(e => e.SahipId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AsiKaydi>(entity =>
        {
            entity.HasOne(a => a.EvcilHayvan)
                .WithMany(e => e.AsiKayitlari)
                .HasForeignKey(a => a.EvcilHayvanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Randevu>(entity =>
        {
            entity.Property(r => r.Ucret)
                .HasConversion<double>();

            entity.HasOne(r => r.EvcilHayvan)
                .WithMany(e => e.Randevular)
                .HasForeignKey(r => r.EvcilHayvanId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Hizmet)
                .WithMany(h => h.Randevular)
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Veteriner)
                .WithMany(v => v.Randevular)
                .HasForeignKey(r => r.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => new { r.VeterinerId, r.BaslangicZamani, r.BitisZamani });
            entity.HasIndex(r => r.Durum);
        });
    }
}

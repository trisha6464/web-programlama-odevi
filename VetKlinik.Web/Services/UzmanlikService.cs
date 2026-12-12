using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IUzmanlikService
{
    Task<List<UzmanlikListeItemViewModel>> TumunuGetirAsync();
    Task<UzmanlikFormViewModel?> IdIleGetirAsync(int id);
    Task<ServisSonucu> OlusturAsync(UzmanlikFormViewModel model);
    Task<ServisSonucu> GuncelleAsync(UzmanlikFormViewModel model);
    Task<ServisSonucu> SilAsync(int id);
}

public class UzmanlikService : IUzmanlikService
{
    private readonly AppDbContext _context;

    public UzmanlikService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UzmanlikListeItemViewModel>> TumunuGetirAsync()
    {
        return await _context.Uzmanliklar
            .OrderBy(u => u.Ad)
            .Select(u => new UzmanlikListeItemViewModel
            {
                Id = u.Id,
                Ad = u.Ad,
                Aciklama = u.Aciklama,
                VeterinerSayisi = u.VeterinerUzmanliklar.Count
            })
            .ToListAsync();
    }

    public async Task<UzmanlikFormViewModel?> IdIleGetirAsync(int id)
    {
        var uzmanlik = await _context.Uzmanliklar.FindAsync(id);
        if (uzmanlik is null)
        {
            return null;
        }

        return new UzmanlikFormViewModel
        {
            Id = uzmanlik.Id,
            Ad = uzmanlik.Ad,
            Aciklama = uzmanlik.Aciklama
        };
    }

    public async Task<ServisSonucu> OlusturAsync(UzmanlikFormViewModel model)
    {
        var ad = model.Ad.Trim();
        var ayniAdVarMi = await _context.Uzmanliklar
            .AnyAsync(u => u.Ad.ToLower() == ad.ToLower());

        if (ayniAdVarMi)
        {
            return ServisSonucu.Hata("Bu isimde bir uzmanlık alanı zaten mevcut.");
        }

        _context.Uzmanliklar.Add(new Uzmanlik
        {
            Ad = ad,
            Aciklama = model.Aciklama?.Trim()
        });

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Uzmanlık alanı başarıyla eklendi.");
    }

    public async Task<ServisSonucu> GuncelleAsync(UzmanlikFormViewModel model)
    {
        var uzmanlik = await _context.Uzmanliklar.FindAsync(model.Id);
        if (uzmanlik is null)
        {
            return ServisSonucu.Hata("Uzmanlık alanı bulunamadı.");
        }

        var ad = model.Ad.Trim();
        var ayniAdVarMi = await _context.Uzmanliklar
            .AnyAsync(u => u.Id != model.Id && u.Ad.ToLower() == ad.ToLower());

        if (ayniAdVarMi)
        {
            return ServisSonucu.Hata("Bu isimde başka bir uzmanlık alanı zaten mevcut.");
        }

        uzmanlik.Ad = ad;
        uzmanlik.Aciklama = model.Aciklama?.Trim();

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Uzmanlık alanı güncellendi.");
    }

    public async Task<ServisSonucu> SilAsync(int id)
    {
        var uzmanlik = await _context.Uzmanliklar.FindAsync(id);
        if (uzmanlik is null)
        {
            return ServisSonucu.Hata("Uzmanlık alanı bulunamadı.");
        }

        var bagliVeterinerVarMi = await _context.VeterinerUzmanliklar.AnyAsync(vu => vu.UzmanlikId == id);
        if (bagliVeterinerVarMi)
        {
            return ServisSonucu.Hata("Bu uzmanlık alanına atanmış veterinerler bulunduğu için silinemez.");
        }

        _context.Uzmanliklar.Remove(uzmanlik);
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Uzmanlık alanı silindi.");
    }
}

using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IHizmetService
{
    Task<List<HizmetListeItemViewModel>> TumunuGetirAsync();
    Task<HizmetFormViewModel?> IdIleGetirAsync(int id);
    Task<ServisSonucu> OlusturAsync(HizmetFormViewModel model);
    Task<ServisSonucu> GuncelleAsync(HizmetFormViewModel model);
    Task<ServisSonucu> SilAsync(int id);
    Task<List<HizmetDto>> ApiAktifHizmetleriGetirAsync();
}

public class HizmetService : IHizmetService
{
    private readonly AppDbContext _context;

    public HizmetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<HizmetListeItemViewModel>> TumunuGetirAsync()
    {
        return await _context.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetListeItemViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                Aciklama = h.Aciklama,
                Aktif = h.Aktif,
                VeterinerSayisi = h.VeterinerHizmetler.Count,
                RandevuSayisi = h.Randevular.Count
            })
            .ToListAsync();
    }

    public async Task<HizmetFormViewModel?> IdIleGetirAsync(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet is null)
        {
            return null;
        }

        return new HizmetFormViewModel
        {
            Id = hizmet.Id,
            Ad = hizmet.Ad,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Aciklama = hizmet.Aciklama,
            Aktif = hizmet.Aktif
        };
    }

    public async Task<ServisSonucu> OlusturAsync(HizmetFormViewModel model)
    {
        var ad = model.Ad.Trim();
        var ayniAdVarMi = await _context.Hizmetler
            .AnyAsync(h => h.Ad.ToLower() == ad.ToLower());

        if (ayniAdVarMi)
        {
            return ServisSonucu.Hata("Bu isimde bir hizmet zaten mevcut.");
        }

        var hizmet = new Hizmet
        {
            Ad = ad,
            SureDakika = model.SureDakika,
            Ucret = model.Ucret,
            Aciklama = model.Aciklama?.Trim(),
            Aktif = model.Aktif
        };

        _context.Hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Hizmet başarıyla eklendi.");
    }

    public async Task<ServisSonucu> GuncelleAsync(HizmetFormViewModel model)
    {
        var hizmet = await _context.Hizmetler.FindAsync(model.Id);
        if (hizmet is null)
        {
            return ServisSonucu.Hata("Hizmet bulunamadı.");
        }

        var ad = model.Ad.Trim();
        var ayniAdVarMi = await _context.Hizmetler
            .AnyAsync(h => h.Id != model.Id && h.Ad.ToLower() == ad.ToLower());

        if (ayniAdVarMi)
        {
            return ServisSonucu.Hata("Bu isimde başka bir hizmet zaten mevcut.");
        }

        hizmet.Ad = ad;
        hizmet.SureDakika = model.SureDakika;
        hizmet.Ucret = model.Ucret;
        hizmet.Aciklama = model.Aciklama?.Trim();
        hizmet.Aktif = model.Aktif;

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Hizmet bilgileri güncellendi.");
    }

    public async Task<ServisSonucu> SilAsync(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet is null)
        {
            return ServisSonucu.Hata("Hizmet bulunamadı.");
        }

        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
        if (randevuVarMi)
        {
            return ServisSonucu.Hata("Bu hizmete bağlı randevular bulunduğu için silinemez. İsterseniz hizmeti pasif duruma getirebilirsiniz.");
        }

        var veterinerAtamasiVarMi = await _context.VeterinerHizmetler.AnyAsync(vh => vh.HizmetId == id);
        if (veterinerAtamasiVarMi)
        {
            return ServisSonucu.Hata("Bu hizmet veterinerlere atanmış durumda olduğu için silinemez. Önce veterinerlerden hizmeti kaldırınız.");
        }

        _context.Hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Hizmet silindi.");
    }

    public async Task<List<HizmetDto>> ApiAktifHizmetleriGetirAsync()
    {
        return await _context.Hizmetler
            .Where(h => h.Aktif)
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetDto
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret,
                Aciklama = h.Aciklama
            })
            .ToListAsync();
    }
}

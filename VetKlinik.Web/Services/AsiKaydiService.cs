using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services;

public interface IAsiKaydiService
{
    Task<AsiKaydiFormViewModel?> YeniFormHazirlaAsync(int evcilHayvanId, string userId);
    Task<AsiKaydiFormViewModel?> FormIcinGetirAsync(int id, string userId);
    Task<ServisSonucu> OlusturAsync(AsiKaydiFormViewModel model, string userId);
    Task<ServisSonucu<int>> GuncelleAsync(AsiKaydiFormViewModel model, string userId);
    Task<ServisSonucu<int>> SilAsync(int id, string userId);

    Task<AsiKaydiFormViewModel?> AdminYeniFormHazirlaAsync(int evcilHayvanId);
    Task<AsiKaydiFormViewModel?> AdminFormIcinGetirAsync(int id);
    Task<ServisSonucu> AdminOlusturAsync(AsiKaydiFormViewModel model);
    Task<ServisSonucu<int>> AdminGuncelleAsync(AsiKaydiFormViewModel model);
    Task<ServisSonucu<int>> AdminSilAsync(int id);

    Task<AsiKaydiFormViewModel?> VeterinerYeniFormHazirlaAsync(int evcilHayvanId, string vetUserId);
    Task<ServisSonucu> VeterinerOlusturAsync(AsiKaydiFormViewModel model, string vetUserId);
}

public class AsiKaydiService : IAsiKaydiService
{
    private readonly AppDbContext _context;

    public AsiKaydiService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AsiKaydiFormViewModel?> YeniFormHazirlaAsync(int evcilHayvanId, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == evcilHayvanId && e.SahipId == userId);

        return hayvan is null ? null : YeniFormOlustur(hayvan);
    }

    public async Task<AsiKaydiFormViewModel?> FormIcinGetirAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        return asi is null ? null : FormModelineDonustur(asi);
    }

    public async Task<ServisSonucu> OlusturAsync(AsiKaydiFormViewModel model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == model.EvcilHayvanId && e.SahipId == userId);

        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await AsiOlusturInternalAsync(hayvan.Id, model);
    }

    public async Task<ServisSonucu<int>> GuncelleAsync(AsiKaydiFormViewModel model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == model.Id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        if (asi is null)
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        return await AsiGuncelleInternalAsync(asi, model);
    }

    public async Task<ServisSonucu<int>> SilAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        if (asi is null)
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        return await AsiSilInternalAsync(asi);
    }

    public async Task<AsiKaydiFormViewModel?> AdminYeniFormHazirlaAsync(int evcilHayvanId)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(evcilHayvanId);
        return hayvan is null ? null : YeniFormOlustur(hayvan);
    }

    public async Task<AsiKaydiFormViewModel?> AdminFormIcinGetirAsync(int id)
    {
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id);

        return asi is null ? null : FormModelineDonustur(asi);
    }

    public async Task<ServisSonucu> AdminOlusturAsync(AsiKaydiFormViewModel model)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(model.EvcilHayvanId);
        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await AsiOlusturInternalAsync(hayvan.Id, model);
    }

    public async Task<ServisSonucu<int>> AdminGuncelleAsync(AsiKaydiFormViewModel model)
    {
        var asi = await _context.AsiKayitlari.FindAsync(model.Id);
        if (asi is null)
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        return await AsiGuncelleInternalAsync(asi, model);
    }

    public async Task<ServisSonucu<int>> AdminSilAsync(int id)
    {
        var asi = await _context.AsiKayitlari.FindAsync(id);
        if (asi is null)
        {
            return ServisSonucu<int>.BulunamadiHatasi("Aşı kaydı bulunamadı.");
        }

        return await AsiSilInternalAsync(asi);
    }

    public async Task<AsiKaydiFormViewModel?> VeterinerYeniFormHazirlaAsync(int evcilHayvanId, string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return null;
        }

        var hayvan = await VeterinerIcinHayvanGetirAsync(evcilHayvanId, vetUserId);
        return hayvan is null ? null : YeniFormOlustur(hayvan);
    }

    public async Task<ServisSonucu> VeterinerOlusturAsync(AsiKaydiFormViewModel model, string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        var hayvan = await VeterinerIcinHayvanGetirAsync(model.EvcilHayvanId, vetUserId);
        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await AsiOlusturInternalAsync(hayvan.Id, model);
    }

    private Task<EvcilHayvan?> VeterinerIcinHayvanGetirAsync(int evcilHayvanId, string vetUserId)
    {
        return _context.EvcilHayvanlar.FirstOrDefaultAsync(e =>
            e.Id == evcilHayvanId
            && e.Randevular.Any(r =>
                r.Veteriner != null
                && r.Veteriner.ApplicationUserId == vetUserId
                && r.Durum != RandevuDurum.IptalEdildi
                && r.Durum != RandevuDurum.Reddedildi));
    }

    internal static List<AsiKaydiListeItemViewModel> AsilariHaritala(IEnumerable<AsiKaydi> asilar)
    {
        var bugun = DateTime.Today;
        var yaklasmaSiniri = bugun.AddDays(30);

        return asilar
            .OrderByDescending(a => a.YapildigiTarih)
            .ThenByDescending(a => a.Id)
            .Select(a =>
            {
                var durum = AsiDozDurumu.Yok;
                int? kalanGun = null;

                if (a.SonrakiDozTarihi.HasValue)
                {
                    var dozTarihi = a.SonrakiDozTarihi.Value.Date;
                    kalanGun = (dozTarihi - bugun).Days;

                    if (dozTarihi < bugun)
                    {
                        durum = AsiDozDurumu.Gecmis;
                    }
                    else if (dozTarihi <= yaklasmaSiniri)
                    {
                        durum = AsiDozDurumu.Yaklasan;
                    }
                    else
                    {
                        durum = AsiDozDurumu.Guncel;
                    }
                }

                return new AsiKaydiListeItemViewModel
                {
                    Id = a.Id,
                    EvcilHayvanId = a.EvcilHayvanId,
                    AsiAdi = a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih,
                    SonrakiDozTarihi = a.SonrakiDozTarihi,
                    Durum = durum,
                    KalanGun = kalanGun
                };
            })
            .ToList();
    }

    private static AsiKaydiFormViewModel YeniFormOlustur(EvcilHayvan hayvan) => new()
    {
        EvcilHayvanId = hayvan.Id,
        EvcilHayvanAd = hayvan.Ad,
        YapildigiTarih = DateTime.Today
    };

    private static AsiKaydiFormViewModel FormModelineDonustur(AsiKaydi asi) => new()
    {
        Id = asi.Id,
        EvcilHayvanId = asi.EvcilHayvanId,
        EvcilHayvanAd = asi.EvcilHayvan?.Ad ?? string.Empty,
        AsiAdi = asi.AsiAdi,
        YapildigiTarih = asi.YapildigiTarih,
        SonrakiDozTarihi = asi.SonrakiDozTarihi
    };

    private async Task<ServisSonucu> AsiOlusturInternalAsync(int evcilHayvanId, AsiKaydiFormViewModel model)
    {
        var tarihHatasi = AsiTarihleriDogrula(model.YapildigiTarih, model.SonrakiDozTarihi);
        if (tarihHatasi is not null)
        {
            return ServisSonucu.Hata(tarihHatasi);
        }

        _context.AsiKayitlari.Add(new AsiKaydi
        {
            EvcilHayvanId = evcilHayvanId,
            AsiAdi = model.AsiAdi.Trim(),
            YapildigiTarih = model.YapildigiTarih.Date,
            SonrakiDozTarihi = model.SonrakiDozTarihi?.Date
        });

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Aşı kaydı eklendi.");
    }

    private async Task<ServisSonucu<int>> AsiGuncelleInternalAsync(AsiKaydi asi, AsiKaydiFormViewModel model)
    {
        var tarihHatasi = AsiTarihleriDogrula(model.YapildigiTarih, model.SonrakiDozTarihi);
        if (tarihHatasi is not null)
        {
            return ServisSonucu<int>.Hata(tarihHatasi);
        }

        asi.AsiAdi = model.AsiAdi.Trim();
        asi.YapildigiTarih = model.YapildigiTarih.Date;
        asi.SonrakiDozTarihi = model.SonrakiDozTarihi?.Date;

        await _context.SaveChangesAsync();
        return ServisSonucu<int>.Basari(asi.EvcilHayvanId, "Aşı kaydı güncellendi.");
    }

    private async Task<ServisSonucu<int>> AsiSilInternalAsync(AsiKaydi asi)
    {
        var evcilHayvanId = asi.EvcilHayvanId;
        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();
        return ServisSonucu<int>.Basari(evcilHayvanId, "Aşı kaydı silindi.");
    }

    private static string? AsiTarihleriDogrula(DateTime yapildigiTarih, DateTime? sonrakiDozTarihi)
    {
        if (yapildigiTarih.Date > DateTime.Today)
        {
            return "Aşının yapıldığı tarih bugünden ileri bir tarih olamaz.";
        }

        if (sonrakiDozTarihi.HasValue && sonrakiDozTarihi.Value.Date <= yapildigiTarih.Date)
        {
            return "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.";
        }

        return null;
    }
}

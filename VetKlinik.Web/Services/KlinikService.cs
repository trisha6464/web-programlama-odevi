using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IKlinikService
{
    Task<KlinikDuzenleViewModel?> GetirAsync();
    Task<ServisSonucu> GuncelleAsync(KlinikDuzenleViewModel model);
}

public class KlinikService : IKlinikService
{
    private readonly AppDbContext _context;

    public KlinikService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<KlinikDuzenleViewModel?> GetirAsync()
    {
        var klinik = await _context.Klinikler
            .Include(k => k.CalismaSaatleri)
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik is null)
        {
            return null;
        }

        var saatSozlugu = klinik.CalismaSaatleri.ToDictionary(s => s.Gun);
        var saatListesi = GunYardimcisi.HaftaSirasi.Select(gun =>
        {
            if (saatSozlugu.TryGetValue(gun, out var kayit))
            {
                return new KlinikCalismaSaatiItemViewModel
                {
                    Id = kayit.Id,
                    Gun = gun,
                    Acilis = kayit.Acilis,
                    Kapanis = kayit.Kapanis,
                    Kapali = kayit.Kapali
                };
            }

            return new KlinikCalismaSaatiItemViewModel
            {
                Gun = gun,
                Acilis = gun == DayOfWeek.Sunday ? null : new TimeOnly(9, 0),
                Kapanis = gun == DayOfWeek.Sunday ? null : new TimeOnly(18, 0),
                Kapali = gun == DayOfWeek.Sunday
            };
        }).ToList();

        return new KlinikDuzenleViewModel
        {
            Id = klinik.Id,
            Ad = klinik.Ad,
            Adres = klinik.Adres,
            Telefon = klinik.Telefon,
            Eposta = klinik.Eposta,
            Aciklama = klinik.Aciklama,
            CalismaSaatleri = saatListesi
        };
    }

    public async Task<ServisSonucu> GuncelleAsync(KlinikDuzenleViewModel model)
    {
        var klinik = await _context.Klinikler
            .Include(k => k.CalismaSaatleri)
            .FirstOrDefaultAsync(k => k.Id == model.Id);

        if (klinik is null)
        {
            return ServisSonucu.Hata("Klinik kaydı bulunamadı.");
        }

        foreach (var item in model.CalismaSaatleri)
        {
            if (!item.Kapali)
            {
                if (!item.Acilis.HasValue || !item.Kapanis.HasValue)
                {
                    return ServisSonucu.Hata($"{GunYardimcisi.TurkceAdi(item.Gun)} günü için açılış ve kapanış saatleri girilmelidir.");
                }

                if (item.Acilis.Value >= item.Kapanis.Value)
                {
                    return ServisSonucu.Hata($"{GunYardimcisi.TurkceAdi(item.Gun)} günü için açılış saati kapanış saatinden önce olmalıdır.");
                }
            }
        }

        klinik.Ad = model.Ad.Trim();
        klinik.Adres = model.Adres?.Trim();
        klinik.Telefon = model.Telefon?.Trim();
        klinik.Eposta = model.Eposta?.Trim();
        klinik.Aciklama = model.Aciklama?.Trim();

        var mevcutSaatler = klinik.CalismaSaatleri.ToDictionary(s => s.Gun);
        foreach (var item in model.CalismaSaatleri)
        {
            if (mevcutSaatler.TryGetValue(item.Gun, out var mevcut))
            {
                mevcut.Kapali = item.Kapali;
                mevcut.Acilis = item.Kapali ? null : item.Acilis;
                mevcut.Kapanis = item.Kapali ? null : item.Kapanis;
            }
            else
            {
                klinik.CalismaSaatleri.Add(new KlinikCalismaSaati
                {
                    KlinikId = klinik.Id,
                    Gun = item.Gun,
                    Kapali = item.Kapali,
                    Acilis = item.Kapali ? null : item.Acilis,
                    Kapanis = item.Kapali ? null : item.Kapanis
                });
            }
        }

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Klinik bilgileri ve çalışma saatleri güncellendi.");
    }
}

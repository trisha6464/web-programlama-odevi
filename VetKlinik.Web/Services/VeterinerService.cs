using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IVeterinerService
{
    Task<List<VeterinerListeItemViewModel>> TumunuGetirAsync();
    Task<VeterinerOlusturViewModel> OlusturModelHazirlaAsync();
    Task OlusturSecenekleriniDoldurAsync(VeterinerOlusturViewModel model);
    Task<ServisSonucu<int>> OlusturAsync(VeterinerOlusturViewModel model);
    Task<VeterinerDuzenleViewModel?> DuzenleGetirAsync(int id);
    Task DuzenleSecenekleriniDoldurAsync(VeterinerDuzenleViewModel model);
    Task<ServisSonucu> GuncelleAsync(VeterinerDuzenleViewModel model);
    Task<ServisSonucu> SilAsync(int id);
    Task<MusaitlikSayfaViewModel?> MusaitlikSayfasiGetirAsync(int veterinerId);
    Task<ServisSonucu> MusaitlikEkleAsync(MusaitlikEkleViewModel model);
    Task<ServisSonucu> MusaitlikSilAsync(int musaitlikId, int veterinerId);

    Task<List<VeterinerOzetDto>> ApiTumunuGetirAsync(string? uzmanlik = null);
    Task<VeterinerDetayDto?> ApiDetayGetirAsync(int id);
}

public class VeterinerService : IVeterinerService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinerService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<VeterinerListeItemViewModel>> TumunuGetirAsync()
    {
        return await _context.Veterinerler
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerListeItemViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                Eposta = v.ApplicationUser != null ? v.ApplicationUser.Email : null,
                Telefon = v.ApplicationUser != null ? v.ApplicationUser.Telefon : null,
                KlinikAdi = v.Klinik != null ? v.Klinik.Ad : string.Empty,
                Uzmanliklar = v.VeterinerUzmanliklar
                    .Where(vu => vu.Uzmanlik != null)
                    .Select(vu => vu.Uzmanlik!.Ad)
                    .OrderBy(a => a)
                    .ToList(),
                Hizmetler = v.VeterinerHizmetler
                    .Where(vh => vh.Hizmet != null)
                    .Select(vh => vh.Hizmet!.Ad)
                    .OrderBy(a => a)
                    .ToList(),
                MusaitlikSayisi = v.MusaitlikSaatleri.Count
            })
            .ToListAsync();
    }

    public async Task<VeterinerOlusturViewModel> OlusturModelHazirlaAsync()
    {
        var model = new VeterinerOlusturViewModel();
        await OlusturSecenekleriniDoldurAsync(model);
        if (model.Klinikler.Count > 0)
        {
            model.KlinikId = model.Klinikler[0].Id;
        }
        return model;
    }

    public async Task OlusturSecenekleriniDoldurAsync(VeterinerOlusturViewModel model)
    {
        var (klinikler, uzmanliklar, hizmetler) = await SecenekleriGetirAsync();
        model.Klinikler = klinikler;
        model.TumUzmanliklar = uzmanliklar;
        model.TumHizmetler = hizmetler;
    }

    public async Task<ServisSonucu<int>> OlusturAsync(VeterinerOlusturViewModel model)
    {
        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
        {
            return ServisSonucu<int>.Hata("Seçilen klinik bulunamadı.");
        }

        var email = model.Email.Trim();
        var mevcutKullanici = await _userManager.FindByEmailAsync(email);
        if (mevcutKullanici is not null)
        {
            return ServisSonucu<int>.Hata("Bu e-posta adresiyle kayıtlı bir kullanıcı zaten mevcut.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            AdSoyad = model.AdSoyad.Trim(),
            Telefon = model.Telefon?.Trim(),
            PhoneNumber = model.Telefon?.Trim(),
            EmailConfirmed = true
        };

        var createUserResult = await _userManager.CreateAsync(user, model.Password);
        if (!createUserResult.Succeeded)
        {
            var hata = string.Join(" ", createUserResult.Errors.Select(e => e.Description));
            return ServisSonucu<int>.Hata(hata);
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, Roller.Veteriner);
        if (!addRoleResult.Succeeded)
        {
            var hata = string.Join(" ", addRoleResult.Errors.Select(e => e.Description));
            return ServisSonucu<int>.Hata(hata);
        }

        var gecerliUzmanlikIdleri = await _context.Uzmanliklar
            .Where(u => model.SeciliUzmanlikIdleri.Contains(u.Id))
            .Select(u => u.Id)
            .ToListAsync();

        var gecerliHizmetIdleri = await _context.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id))
            .Select(h => h.Id)
            .ToListAsync();

        var veteriner = new Veteriner
        {
            KlinikId = model.KlinikId,
            ApplicationUserId = user.Id,
            AdSoyad = model.AdSoyad.Trim(),
            Unvan = model.Unvan?.Trim(),
            VeterinerUzmanliklar = gecerliUzmanlikIdleri
                .Select(uid => new VeterinerUzmanlik { UzmanlikId = uid })
                .ToList(),
            VeterinerHizmetler = gecerliHizmetIdleri
                .Select(hid => new VeterinerHizmet { HizmetId = hid })
                .ToList()
        };

        _context.Veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return ServisSonucu<int>.Basari(veteriner.Id, "Veteriner ve giriş hesabı başarıyla oluşturuldu.");
    }

    public async Task<VeterinerDuzenleViewModel?> DuzenleGetirAsync(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .Include(v => v.VeterinerUzmanliklar)
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner is null)
        {
            return null;
        }

        var model = new VeterinerDuzenleViewModel
        {
            Id = veteriner.Id,
            KlinikId = veteriner.KlinikId,
            AdSoyad = veteriner.AdSoyad,
            Unvan = veteriner.Unvan,
            Email = veteriner.ApplicationUser?.Email,
            Telefon = veteriner.ApplicationUser?.Telefon,
            SeciliUzmanlikIdleri = veteriner.VeterinerUzmanliklar.Select(vu => vu.UzmanlikId).ToList(),
            SeciliHizmetIdleri = veteriner.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList()
        };

        await DuzenleSecenekleriniDoldurAsync(model);
        return model;
    }

    public async Task DuzenleSecenekleriniDoldurAsync(VeterinerDuzenleViewModel model)
    {
        var (klinikler, uzmanliklar, hizmetler) = await SecenekleriGetirAsync();
        model.Klinikler = klinikler;
        model.TumUzmanliklar = uzmanliklar;
        model.TumHizmetler = hizmetler;
    }

    public async Task<ServisSonucu> GuncelleAsync(VeterinerDuzenleViewModel model)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .Include(v => v.VeterinerUzmanliklar)
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == model.Id);

        if (veteriner is null)
        {
            return ServisSonucu.Hata("Veteriner kaydı bulunamadı.");
        }

        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
        {
            return ServisSonucu.Hata("Seçilen klinik bulunamadı.");
        }

        veteriner.KlinikId = model.KlinikId;
        veteriner.AdSoyad = model.AdSoyad.Trim();
        veteriner.Unvan = model.Unvan?.Trim();

        if (veteriner.ApplicationUser is not null)
        {
            veteriner.ApplicationUser.AdSoyad = veteriner.AdSoyad;
            veteriner.ApplicationUser.Telefon = model.Telefon?.Trim();
            veteriner.ApplicationUser.PhoneNumber = model.Telefon?.Trim();
        }

        var gecerliUzmanlikIdleri = await _context.Uzmanliklar
            .Where(u => model.SeciliUzmanlikIdleri.Contains(u.Id))
            .Select(u => u.Id)
            .ToHashSetAsync();

        var silinecekUzmanliklar = veteriner.VeterinerUzmanliklar
            .Where(vu => !gecerliUzmanlikIdleri.Contains(vu.UzmanlikId))
            .ToList();
        _context.VeterinerUzmanliklar.RemoveRange(silinecekUzmanliklar);

        var mevcutUzmanlikIdleri = veteriner.VeterinerUzmanliklar.Select(vu => vu.UzmanlikId).ToHashSet();
        foreach (var uid in gecerliUzmanlikIdleri.Where(id => !mevcutUzmanlikIdleri.Contains(id)))
        {
            veteriner.VeterinerUzmanliklar.Add(new VeterinerUzmanlik
            {
                VeterinerId = veteriner.Id,
                UzmanlikId = uid
            });
        }

        var gecerliHizmetIdleri = await _context.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id))
            .Select(h => h.Id)
            .ToHashSetAsync();

        var silinecekHizmetler = veteriner.VeterinerHizmetler
            .Where(vh => !gecerliHizmetIdleri.Contains(vh.HizmetId))
            .ToList();
        _context.VeterinerHizmetler.RemoveRange(silinecekHizmetler);

        var mevcutHizmetIdleri = veteriner.VeterinerHizmetler.Select(vh => vh.HizmetId).ToHashSet();
        foreach (var hid in gecerliHizmetIdleri.Where(id => !mevcutHizmetIdleri.Contains(id)))
        {
            veteriner.VeterinerHizmetler.Add(new VeterinerHizmet
            {
                VeterinerId = veteriner.Id,
                HizmetId = hid
            });
        }

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Veteriner bilgileri güncellendi.");
    }

    public async Task<ServisSonucu> SilAsync(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.VeterinerUzmanliklar)
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.MusaitlikSaatleri)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner is null)
        {
            return ServisSonucu.Hata("Veteriner kaydı bulunamadı.");
        }

        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.VeterinerId == id);
        if (randevuVarMi)
        {
            return ServisSonucu.Hata("Bu veterinere bağlı randevu kayıtları bulunduğu için silinemez.");
        }

        if (!string.IsNullOrEmpty(veteriner.ApplicationUserId))
        {
            var evcilHayvanVarMi = await _context.EvcilHayvanlar
                .AnyAsync(e => e.SahipId == veteriner.ApplicationUserId);
            if (evcilHayvanVarMi)
            {
                return ServisSonucu.Hata("Bu veterinerin kullanıcı hesabına bağlı evcil hayvan kayıtları bulunduğu için silinemez.");
            }
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.VeterinerUzmanliklar.RemoveRange(veteriner.VeterinerUzmanliklar);
        _context.VeterinerHizmetler.RemoveRange(veteriner.VeterinerHizmetler);
        _context.MusaitlikSaatleri.RemoveRange(veteriner.MusaitlikSaatleri);
        _context.Veterinerler.Remove(veteriner);

        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(veteriner.ApplicationUserId))
        {
            var user = await _userManager.FindByIdAsync(veteriner.ApplicationUserId);
            if (user is not null)
            {
                var deleteUserResult = await _userManager.DeleteAsync(user);
                if (!deleteUserResult.Succeeded)
                {
                    var hata = string.Join(" ", deleteUserResult.Errors.Select(e => e.Description));
                    return ServisSonucu.Hata(hata);
                }
            }
        }

        await transaction.CommitAsync();
        return ServisSonucu.Basari("Veteriner kaydı ve bağlı kullanıcı hesabı silindi.");
    }

    public async Task<MusaitlikSayfaViewModel?> MusaitlikSayfasiGetirAsync(int veterinerId)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.MusaitlikSaatleri)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);

        if (veteriner is null)
        {
            return null;
        }

        var saatler = veteriner.MusaitlikSaatleri
            .OrderBy(m => GunYardimcisi.HaftaSiraNo(m.Gun))
            .ThenBy(m => m.Baslangic)
            .Select(m => new MusaitlikItemViewModel
            {
                Id = m.Id,
                Gun = m.Gun,
                Baslangic = m.Baslangic,
                Bitis = m.Bitis
            })
            .ToList();

        return new MusaitlikSayfaViewModel
        {
            VeterinerId = veteriner.Id,
            VeterinerAdSoyad = veteriner.AdSoyad,
            VeterinerUnvan = veteriner.Unvan,
            Saatler = saatler,
            YeniSaat = new MusaitlikEkleViewModel { VeterinerId = veteriner.Id }
        };
    }

    public async Task<ServisSonucu> MusaitlikEkleAsync(MusaitlikEkleViewModel model)
    {
        var veterinerVarMi = await _context.Veterinerler.AnyAsync(v => v.Id == model.VeterinerId);
        if (!veterinerVarMi)
        {
            return ServisSonucu.Hata("Veteriner kaydı bulunamadı.");
        }

        if (model.Baslangic >= model.Bitis)
        {
            return ServisSonucu.Hata("Başlangıç saati bitiş saatinden önce olmalıdır.");
        }

        var ayniGunSaatleri = await _context.MusaitlikSaatleri
            .Where(m => m.VeterinerId == model.VeterinerId && m.Gun == model.Gun)
            .ToListAsync();

        var cakisiyorMu = ayniGunSaatleri.Any(m =>
            m.Baslangic < model.Bitis && model.Baslangic < m.Bitis);

        if (cakisiyorMu)
        {
            return ServisSonucu.Hata($"{GunYardimcisi.TurkceAdi(model.Gun)} günü için girilen saat aralığı mevcut bir müsaitlik kaydıyla çakışıyor.");
        }

        _context.MusaitlikSaatleri.Add(new MusaitlikSaati
        {
            VeterinerId = model.VeterinerId,
            Gun = model.Gun,
            Baslangic = model.Baslangic,
            Bitis = model.Bitis
        });

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Müsaitlik saati eklendi.");
    }

    public async Task<ServisSonucu> MusaitlikSilAsync(int musaitlikId, int veterinerId)
    {
        var kayit = await _context.MusaitlikSaatleri
            .FirstOrDefaultAsync(m => m.Id == musaitlikId && m.VeterinerId == veterinerId);

        if (kayit is null)
        {
            return ServisSonucu.Hata("Müsaitlik kaydı bulunamadı.");
        }

        _context.MusaitlikSaatleri.Remove(kayit);
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Müsaitlik saati silindi.");
    }

    public async Task<List<VeterinerOzetDto>> ApiTumunuGetirAsync(string? uzmanlik = null)
    {
        var query = _context.Veterinerler.AsQueryable();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            var filtre = uzmanlik.Trim().ToLower();
            query = query.Where(v => v.VeterinerUzmanliklar.Any(vu =>
                vu.Uzmanlik != null && vu.Uzmanlik.Ad.ToLower().Contains(filtre)));
        }

        return await query
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerOzetDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan,
                KlinikAdi = v.Klinik != null ? v.Klinik.Ad : string.Empty,
                Uzmanliklar = v.VeterinerUzmanliklar
                    .Where(vu => vu.Uzmanlik != null)
                    .Select(vu => vu.Uzmanlik!.Ad)
                    .OrderBy(a => a)
                    .ToList(),
                Hizmetler = v.VeterinerHizmetler
                    .Where(vh => vh.Hizmet != null && vh.Hizmet.Aktif)
                    .Select(vh => vh.Hizmet!.Ad)
                    .OrderBy(a => a)
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<VeterinerDetayDto?> ApiDetayGetirAsync(int id)
    {
        var ham = await _context.Veterinerler
            .Where(v => v.Id == id)
            .Select(v => new
            {
                v.Id,
                v.AdSoyad,
                v.Unvan,
                Eposta = v.ApplicationUser != null ? v.ApplicationUser.Email : null,
                Telefon = v.ApplicationUser != null ? v.ApplicationUser.Telefon : null,
                KlinikAdi = v.Klinik != null ? v.Klinik.Ad : string.Empty,
                KlinikAdres = v.Klinik != null ? v.Klinik.Adres : string.Empty,
                Uzmanliklar = v.VeterinerUzmanliklar
                    .Where(vu => vu.Uzmanlik != null)
                    .Select(vu => vu.Uzmanlik!.Ad)
                    .OrderBy(a => a)
                    .ToList(),
                Hizmetler = v.VeterinerHizmetler
                    .Where(vh => vh.Hizmet != null && vh.Hizmet.Aktif)
                    .Select(vh => new VeterinerHizmetBilgiDto
                    {
                        Id = vh.Hizmet!.Id,
                        Ad = vh.Hizmet.Ad,
                        SureDakika = vh.Hizmet.SureDakika,
                        Ucret = vh.Hizmet.Ucret
                    })
                    .OrderBy(h => h.Ad)
                    .ToList(),
                Musaitlikler = v.MusaitlikSaatleri
                    .Select(m => new { m.Gun, m.Baslangic, m.Bitis })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (ham is null)
        {
            return null;
        }

        return new VeterinerDetayDto
        {
            Id = ham.Id,
            AdSoyad = ham.AdSoyad,
            Unvan = ham.Unvan,
            Eposta = ham.Eposta,
            Telefon = ham.Telefon,
            KlinikAdi = ham.KlinikAdi,
            KlinikAdres = ham.KlinikAdres ?? string.Empty,
            Uzmanliklar = ham.Uzmanliklar,
            Hizmetler = ham.Hizmetler,
            MusaitlikSaatleri = ham.Musaitlikler
                .OrderBy(m => GunYardimcisi.HaftaSiraNo(m.Gun))
                .ThenBy(m => m.Baslangic)
                .Select(m => new MusaitlikSaatiDto
                {
                    Gun = GunYardimcisi.TurkceAdi(m.Gun),
                    Baslangic = m.Baslangic,
                    Bitis = m.Bitis
                })
                .ToList()
        };
    }

    private async Task<(List<SecimOgesiViewModel> Klinikler, List<SecimOgesiViewModel> Uzmanliklar, List<SecimOgesiViewModel> Hizmetler)> SecenekleriGetirAsync()
    {
        var klinikler = await _context.Klinikler
            .OrderBy(k => k.Ad)
            .Select(k => new SecimOgesiViewModel { Id = k.Id, Ad = k.Ad })
            .ToListAsync();

        var uzmanliklar = await _context.Uzmanliklar
            .OrderBy(u => u.Ad)
            .Select(u => new SecimOgesiViewModel { Id = u.Id, Ad = u.Ad })
            .ToListAsync();

        var hizmetler = await _context.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new SecimOgesiViewModel { Id = h.Id, Ad = h.Ad })
            .ToListAsync();

        return (klinikler, uzmanliklar, hizmetler);
    }
}

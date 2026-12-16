using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IEvcilHayvanService
{
    Task<List<EvcilHayvanListeItemViewModel>> SahibinHayvanlariniGetirAsync(string userId);
    Task<EvcilHayvanDetayViewModel?> GetByIdForOwnerAsync(int id, string userId);
    Task<EvcilHayvanFormViewModel?> FormIcinGetirAsync(int id, string userId);
    Task<ServisSonucu<int>> OlusturAsync(EvcilHayvanFormViewModel model, string userId);
    Task<ServisSonucu> GuncelleAsync(EvcilHayvanFormViewModel model, string userId);
    Task<ServisSonucu> SilAsync(int id, string userId);

    Task<List<AdminEvcilHayvanListeItemViewModel>> TumunuGetirAsync();
    Task<AdminEvcilHayvanDetayViewModel?> AdminDetayGetirAsync(int id);
    Task<AdminEvcilHayvanFormViewModel?> AdminFormIcinGetirAsync(int id);
    Task<List<SahipSecimViewModel>> SahipSecenekleriniGetirAsync();
    Task<ServisSonucu<int>> AdminOlusturAsync(AdminEvcilHayvanFormViewModel model);
    Task<ServisSonucu> AdminGuncelleAsync(AdminEvcilHayvanFormViewModel model);
    Task<ServisSonucu> AdminSilAsync(int id);

    Task<List<VeterinerHastaListeItemViewModel>> VeterinerHastalariniGetirAsync(string vetUserId);
    Task<EvcilHayvanDetayViewModel?> VeterinerHastaDetayGetirAsync(int evcilHayvanId, string vetUserId);

    Task<ServisSonucu<HayvanAsiGecmisiYanitDto>> ApiAsiGecmisiGetirAsync(int evcilHayvanId, string userId, bool adminMi);
    Task<ServisSonucu<int>> SahibinHayvanIdisiniAdaGoreBulAsync(string hayvanAdi, string userId);
    Task<ServisSonucu<HayvanAsiGecmisiYanitDto>> AdaGoreAsiTakvimiGetirAsync(string hayvanAdi, string userId);
}

public class EvcilHayvanService : IEvcilHayvanService
{
    private const long MaxFotoBoyutuByte = 2 * 1024 * 1024;
    private const string FotoUrlPrefix = "/uploads/pets/";
    private static readonly string[] IzinliUzantilar = [".jpg", ".jpeg", ".png"];
    private static readonly byte[] PngImza = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly UserManager<ApplicationUser> _userManager;

    public EvcilHayvanService(
        AppDbContext context,
        IWebHostEnvironment env,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _env = env;
        _userManager = userManager;
    }

    public async Task<List<EvcilHayvanListeItemViewModel>> SahibinHayvanlariniGetirAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return new List<EvcilHayvanListeItemViewModel>();
        }

        var bugun = DateTime.Today;
        var yaklasmaSiniri = bugun.AddDays(30);

        return await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .OrderBy(e => e.Ad)
            .Select(e => new EvcilHayvanListeItemViewModel
            {
                Id = e.Id,
                Ad = e.Ad,
                Tur = e.Tur,
                Irk = e.Irk,
                DogumTarihi = e.DogumTarihi,
                Kilo = e.Kilo,
                FotoYolu = e.FotoYolu,
                AsiSayisi = e.AsiKayitlari.Count,
                GecmisAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date < bugun),
                YaklasanAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date >= bugun && a.SonrakiDozTarihi.Value.Date <= yaklasmaSiniri)
            })
            .ToListAsync();
    }

    public async Task<EvcilHayvanDetayViewModel?> GetByIdForOwnerAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan is null)
        {
            return null;
        }

        return new EvcilHayvanDetayViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            FotoYolu = hayvan.FotoYolu,
            SahipAdSoyad = hayvan.Sahip?.AdSoyad ?? string.Empty,
            Asilar = AsiKaydiService.AsilariHaritala(hayvan.AsiKayitlari)
        };
    }

    public async Task<EvcilHayvanFormViewModel?> FormIcinGetirAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan is null)
        {
            return null;
        }

        return new EvcilHayvanFormViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            MevcutFotoYolu = hayvan.FotoYolu
        };
    }

    public async Task<ServisSonucu<int>> OlusturAsync(EvcilHayvanFormViewModel model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<int>.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        return await HayvanOlusturInternalAsync(
            userId,
            model.Ad,
            model.Tur,
            model.Irk,
            model.DogumTarihi,
            model.Kilo,
            model.Foto);
    }

    public async Task<ServisSonucu> GuncelleAsync(EvcilHayvanFormViewModel model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == model.Id && e.SahipId == userId);

        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await HayvanGuncelleInternalAsync(
            hayvan,
            hayvan.SahipId,
            model.Ad,
            model.Tur,
            model.Irk,
            model.DogumTarihi,
            model.Kilo,
            model.Foto,
            model.FotografiKaldir);
    }

    public async Task<ServisSonucu> SilAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await HayvanSilInternalAsync(hayvan);
    }

    public async Task<List<AdminEvcilHayvanListeItemViewModel>> TumunuGetirAsync()
    {
        var bugun = DateTime.Today;
        var yaklasmaSiniri = bugun.AddDays(30);

        return await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .OrderBy(e => e.Ad)
            .ThenBy(e => e.Id)
            .Select(e => new AdminEvcilHayvanListeItemViewModel
            {
                Id = e.Id,
                Ad = e.Ad,
                Tur = e.Tur,
                Irk = e.Irk,
                DogumTarihi = e.DogumTarihi,
                Kilo = e.Kilo,
                FotoYolu = e.FotoYolu,
                SahipId = e.SahipId,
                SahipAdSoyad = e.Sahip != null ? e.Sahip.AdSoyad : string.Empty,
                SahipEmail = e.Sahip != null ? e.Sahip.Email : null,
                AsiSayisi = e.AsiKayitlari.Count,
                GecmisAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date < bugun),
                YaklasanAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date >= bugun && a.SonrakiDozTarihi.Value.Date <= yaklasmaSiniri)
            })
            .ToListAsync();
    }

    public async Task<AdminEvcilHayvanDetayViewModel?> AdminDetayGetirAsync(int id)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (hayvan is null)
        {
            return null;
        }

        return new AdminEvcilHayvanDetayViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            FotoYolu = hayvan.FotoYolu,
            SahipId = hayvan.SahipId,
            SahipAdSoyad = hayvan.Sahip?.AdSoyad ?? string.Empty,
            SahipEmail = hayvan.Sahip?.Email,
            Asilar = AsiKaydiService.AsilariHaritala(hayvan.AsiKayitlari)
        };
    }

    public async Task<AdminEvcilHayvanFormViewModel?> AdminFormIcinGetirAsync(int id)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(id);
        if (hayvan is null)
        {
            return null;
        }

        var sahipler = await SahipSecenekleriniGetirAsync(hayvan.SahipId);

        return new AdminEvcilHayvanFormViewModel
        {
            Id = hayvan.Id,
            SahipId = hayvan.SahipId,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            MevcutFotoYolu = hayvan.FotoYolu,
            Sahipler = sahipler
        };
    }

    public Task<List<SahipSecimViewModel>> SahipSecenekleriniGetirAsync()
        => SahipSecenekleriniGetirAsync(null);

    public async Task<ServisSonucu<int>> AdminOlusturAsync(AdminEvcilHayvanFormViewModel model)
    {
        var sahipVarMi = await _context.Users.AnyAsync(u => u.Id == model.SahipId);
        if (!sahipVarMi)
        {
            return ServisSonucu<int>.Hata("Seçilen sahip bulunamadı.");
        }

        return await HayvanOlusturInternalAsync(
            model.SahipId,
            model.Ad,
            model.Tur,
            model.Irk,
            model.DogumTarihi,
            model.Kilo,
            model.Foto);
    }

    public async Task<ServisSonucu> AdminGuncelleAsync(AdminEvcilHayvanFormViewModel model)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(model.Id);
        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        var sahipVarMi = await _context.Users.AnyAsync(u => u.Id == model.SahipId);
        if (!sahipVarMi)
        {
            return ServisSonucu.Hata("Seçilen sahip bulunamadı.");
        }

        return await HayvanGuncelleInternalAsync(
            hayvan,
            model.SahipId,
            model.Ad,
            model.Tur,
            model.Irk,
            model.DogumTarihi,
            model.Kilo,
            model.Foto,
            model.FotografiKaldir);
    }

    public async Task<ServisSonucu> AdminSilAsync(int id)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (hayvan is null)
        {
            return ServisSonucu.BulunamadiHatasi("Evcil hayvan kaydı bulunamadı.");
        }

        return await HayvanSilInternalAsync(hayvan);
    }

    public async Task<List<VeterinerHastaListeItemViewModel>> VeterinerHastalariniGetirAsync(string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return new List<VeterinerHastaListeItemViewModel>();
        }

        var bugun = DateTime.Today;
        var yaklasmaSiniri = bugun.AddDays(30);

        return await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Where(e => e.Randevular.Any(r =>
                r.Veteriner != null
                && r.Veteriner.ApplicationUserId == vetUserId
                && r.Durum != RandevuDurum.IptalEdildi
                && r.Durum != RandevuDurum.Reddedildi))
            .OrderBy(e => e.Ad)
            .Select(e => new VeterinerHastaListeItemViewModel
            {
                Id = e.Id,
                Ad = e.Ad,
                Tur = e.Tur,
                Irk = e.Irk,
                DogumTarihi = e.DogumTarihi,
                Kilo = e.Kilo,
                FotoYolu = e.FotoYolu,
                SahipAdSoyad = e.Sahip != null ? e.Sahip.AdSoyad : string.Empty,
                SahipTelefon = e.Sahip != null ? e.Sahip.Telefon : null,
                AsiSayisi = e.AsiKayitlari.Count,
                GecmisAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date < bugun),
                YaklasanAsiSayisi = e.AsiKayitlari.Count(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi.Value.Date >= bugun && a.SonrakiDozTarihi.Value.Date <= yaklasmaSiniri),
                RandevuSayisi = e.Randevular.Count(r =>
                    r.Veteriner != null
                    && r.Veteriner.ApplicationUserId == vetUserId
                    && r.Durum != RandevuDurum.IptalEdildi
                    && r.Durum != RandevuDurum.Reddedildi)
            })
            .ToListAsync();
    }

    public async Task<EvcilHayvanDetayViewModel?> VeterinerHastaDetayGetirAsync(int evcilHayvanId, string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return null;
        }

        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == evcilHayvanId
                && e.Randevular.Any(r =>
                    r.Veteriner != null
                    && r.Veteriner.ApplicationUserId == vetUserId
                    && r.Durum != RandevuDurum.IptalEdildi
                    && r.Durum != RandevuDurum.Reddedildi));

        if (hayvan is null)
        {
            return null;
        }

        return new EvcilHayvanDetayViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            FotoYolu = hayvan.FotoYolu,
            SahipAdSoyad = hayvan.Sahip?.AdSoyad ?? string.Empty,
            Asilar = AsiKaydiService.AsilariHaritala(hayvan.AsiKayitlari)
        };
    }

    public async Task<ServisSonucu<HayvanAsiGecmisiYanitDto>> ApiAsiGecmisiGetirAsync(int evcilHayvanId, string userId, bool adminMi)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Where(e => e.Id == evcilHayvanId)
            .Select(e => new
            {
                e.Id,
                e.SahipId,
                e.Ad,
                e.Tur,
                e.Irk,
                SahipAdSoyad = e.Sahip != null ? e.Sahip.AdSoyad : string.Empty,
                Asilar = e.AsiKayitlari
                    .OrderByDescending(a => a.YapildigiTarih)
                    .ThenByDescending(a => a.Id)
                    .Select(a => new
                    {
                        a.Id,
                        a.AsiAdi,
                        a.YapildigiTarih,
                        a.SonrakiDozTarihi
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (hayvan is null)
        {
            return ServisSonucu<HayvanAsiGecmisiYanitDto>.BulunamadiHatasi("Evcil hayvan bulunamadı.");
        }

        if (!adminMi && hayvan.SahipId != userId)
        {
            return ServisSonucu<HayvanAsiGecmisiYanitDto>.YetkisizHatasi("Bu evcil hayvanın aşı geçmişine erişim yetkiniz bulunmamaktadır.");
        }

        var bugun = DateTime.Today;
        var yaklasmaSiniri = bugun.AddDays(30);

        var tumAsilar = hayvan.Asilar.Select(a =>
        {
            string durum;
            int? kalanGun = null;

            if (a.SonrakiDozTarihi.HasValue)
            {
                var dozTarihi = a.SonrakiDozTarihi.Value.Date;
                kalanGun = (dozTarihi - bugun).Days;

                durum = dozTarihi < bugun
                    ? "Süresi Geçmiş"
                    : dozTarihi <= yaklasmaSiniri
                        ? "Yaklaşıyor"
                        : "Planlandı";
            }
            else
            {
                durum = "Sonraki Doz Yok";
            }

            return new AsiGecmisiKayitDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                Durum = durum,
                KalanGun = kalanGun
            };
        }).ToList();

        var dto = new HayvanAsiGecmisiYanitDto
        {
            EvcilHayvanId = hayvan.Id,
            EvcilHayvanAd = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            SahipAdSoyad = hayvan.SahipAdSoyad,
            GecmisAsilar = tumAsilar.Where(a => a.Durum == "Süresi Geçmiş").ToList(),
            YaklasanAsilar = tumAsilar.Where(a => a.Durum == "Yaklaşıyor").ToList(),
            TumAsilar = tumAsilar
        };

        return ServisSonucu<HayvanAsiGecmisiYanitDto>.Basari(dto);
    }

    public async Task<ServisSonucu<int>> SahibinHayvanIdisiniAdaGoreBulAsync(string hayvanAdi, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<int>.YetkisizHatasi("Kullanıcı kimliği doğrulanamadı.");
        }

        if (string.IsNullOrWhiteSpace(hayvanAdi))
        {
            return ServisSonucu<int>.Hata("Evcil hayvan adı boş bırakılamaz.");
        }

        var aranan = hayvanAdi.Trim().ToLower();
        var kullaniciHayvanlari = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .Select(e => new { e.Id, e.Ad })
            .ToListAsync();

        var tamEslesme = kullaniciHayvanlari
            .Where(e => e.Ad.Trim().ToLower() == aranan)
            .ToList();

        if (tamEslesme.Count == 1)
        {
            return ServisSonucu<int>.Basari(tamEslesme[0].Id);
        }

        var kismiEslesme = kullaniciHayvanlari
            .Where(e => e.Ad.ToLower().Contains(aranan))
            .ToList();

        if (kismiEslesme.Count == 1)
        {
            return ServisSonucu<int>.Basari(kismiEslesme[0].Id);
        }

        if (kismiEslesme.Count > 1)
        {
            var adlar = string.Join(", ", kismiEslesme.Select(x => x.Ad));
            return ServisSonucu<int>.Hata($"Birden fazla evcil hayvanınız eşleşti ({adlar}). Lütfen tam adı belirtiniz.");
        }

        return ServisSonucu<int>.BulunamadiHatasi($"'{hayvanAdi.Trim()}' adında kayıtlı bir evcil hayvanınız bulunamadı.");
    }

    public async Task<ServisSonucu<HayvanAsiGecmisiYanitDto>> AdaGoreAsiTakvimiGetirAsync(string hayvanAdi, string userId)
    {
        var hayvanSonucu = await SahibinHayvanIdisiniAdaGoreBulAsync(hayvanAdi, userId);
        if (!hayvanSonucu.Basarili)
        {
            return new ServisSonucu<HayvanAsiGecmisiYanitDto>(
                false,
                null,
                hayvanSonucu.Mesaj,
                Bulunamadi: hayvanSonucu.Bulunamadi,
                Yetkisiz: hayvanSonucu.Yetkisiz);
        }

        return await ApiAsiGecmisiGetirAsync(hayvanSonucu.Veri, userId, adminMi: false);
    }

    private async Task<List<SahipSecimViewModel>> SahipSecenekleriniGetirAsync(string? zorunluSahipId)
    {
        var uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);
        var liste = uyeler
            .OrderBy(u => u.AdSoyad)
            .Select(u => new SahipSecimViewModel
            {
                Id = u.Id,
                Ad = string.IsNullOrWhiteSpace(u.Email) ? u.AdSoyad : $"{u.AdSoyad} ({u.Email})"
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(zorunluSahipId) && liste.All(x => x.Id != zorunluSahipId))
        {
            var mevcutSahip = await _context.Users.FindAsync(zorunluSahipId);
            if (mevcutSahip is not null)
            {
                liste.Add(new SahipSecimViewModel
                {
                    Id = mevcutSahip.Id,
                    Ad = string.IsNullOrWhiteSpace(mevcutSahip.Email)
                        ? mevcutSahip.AdSoyad
                        : $"{mevcutSahip.AdSoyad} ({mevcutSahip.Email})"
                });
            }
        }

        return liste;
    }

    private async Task<ServisSonucu<int>> HayvanOlusturInternalAsync(
        string sahipId,
        string ad,
        string tur,
        string? irk,
        DateTime? dogumTarihi,
        double? kilo,
        IFormFile? foto)
    {
        var tarihHatasi = DogumTarihiDogrula(dogumTarihi);
        if (tarihHatasi is not null)
        {
            return ServisSonucu<int>.Hata(tarihHatasi);
        }

        string? kaydedilenFotoYolu = null;
        if (foto is not null)
        {
            var fotoSonucu = await FotoKaydetAsync(foto);
            if (!fotoSonucu.Basarili)
            {
                return ServisSonucu<int>.Hata(fotoSonucu.Mesaj ?? "Fotoğraf yüklenemedi.");
            }
            kaydedilenFotoYolu = fotoSonucu.Veri;
        }

        var hayvan = new EvcilHayvan
        {
            SahipId = sahipId,
            Ad = ad.Trim(),
            Tur = tur.Trim(),
            Irk = string.IsNullOrWhiteSpace(irk) ? null : irk.Trim(),
            DogumTarihi = dogumTarihi?.Date,
            Kilo = kilo,
            FotoYolu = kaydedilenFotoYolu
        };

        try
        {
            _context.EvcilHayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
            return ServisSonucu<int>.Basari(hayvan.Id, "Evcil hayvan kaydı oluşturuldu.");
        }
        catch
        {
            FotoSil(kaydedilenFotoYolu);
            throw;
        }
    }

    private async Task<ServisSonucu> HayvanGuncelleInternalAsync(
        EvcilHayvan hayvan,
        string sahipId,
        string ad,
        string tur,
        string? irk,
        DateTime? dogumTarihi,
        double? kilo,
        IFormFile? foto,
        bool fotografiKaldir)
    {
        var tarihHatasi = DogumTarihiDogrula(dogumTarihi);
        if (tarihHatasi is not null)
        {
            return ServisSonucu.Hata(tarihHatasi);
        }

        var eskiFotoYolu = hayvan.FotoYolu;
        string? yeniFotoYolu = null;

        if (foto is not null)
        {
            var fotoSonucu = await FotoKaydetAsync(foto);
            if (!fotoSonucu.Basarili)
            {
                return ServisSonucu.Hata(fotoSonucu.Mesaj ?? "Fotoğraf yüklenemedi.");
            }
            yeniFotoYolu = fotoSonucu.Veri;
        }

        hayvan.SahipId = sahipId;
        hayvan.Ad = ad.Trim();
        hayvan.Tur = tur.Trim();
        hayvan.Irk = string.IsNullOrWhiteSpace(irk) ? null : irk.Trim();
        hayvan.DogumTarihi = dogumTarihi?.Date;
        hayvan.Kilo = kilo;

        if (yeniFotoYolu is not null)
        {
            hayvan.FotoYolu = yeniFotoYolu;
        }
        else if (fotografiKaldir)
        {
            hayvan.FotoYolu = null;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            FotoSil(yeniFotoYolu);
            throw;
        }

        if ((yeniFotoYolu is not null || fotografiKaldir) && !string.IsNullOrWhiteSpace(eskiFotoYolu))
        {
            FotoSil(eskiFotoYolu);
        }

        return ServisSonucu.Basari("Evcil hayvan bilgileri güncellendi.");
    }

    private async Task<ServisSonucu> HayvanSilInternalAsync(EvcilHayvan hayvan)
    {
        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == hayvan.Id);
        if (randevuVarMi)
        {
            return ServisSonucu.Hata("Bu evcil hayvana ait randevu kayıtları bulunduğu için silinemez.");
        }

        var eskiFotoYolu = hayvan.FotoYolu;

        if (hayvan.AsiKayitlari.Count > 0)
        {
            _context.AsiKayitlari.RemoveRange(hayvan.AsiKayitlari);
        }

        _context.EvcilHayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();

        FotoSil(eskiFotoYolu);
        return ServisSonucu.Basari("Evcil hayvan kaydı silindi.");
    }

    private static string? DogumTarihiDogrula(DateTime? dogumTarihi)
    {
        if (dogumTarihi.HasValue && dogumTarihi.Value.Date > DateTime.Today)
        {
            return "Doğum tarihi bugünden ileri bir tarih olamaz.";
        }

        return null;
    }

    private async Task<ServisSonucu<string>> FotoKaydetAsync(IFormFile foto)
    {
        if (foto.Length == 0)
        {
            return ServisSonucu<string>.Hata("Yüklenen fotoğraf dosyası boş olamaz.");
        }

        if (foto.Length > MaxFotoBoyutuByte)
        {
            return ServisSonucu<string>.Hata("Fotoğraf boyutu en fazla 2 MB olabilir.");
        }

        var uzanti = Path.GetExtension(foto.FileName).ToLowerInvariant();
        if (!IzinliUzantilar.Contains(uzanti))
        {
            return ServisSonucu<string>.Hata("Yalnızca JPG ve PNG formatındaki fotoğraflar yüklenebilir.");
        }

        var icerikGecerliMi = await GorselImzasiGecerliMiAsync(foto, uzanti);
        if (!icerikGecerliMi)
        {
            return ServisSonucu<string>.Hata("Dosya içeriği seçilen JPG veya PNG formatıyla uyuşmuyor.");
        }

        var klasorYolu = Path.Combine(_env.WebRootPath, "uploads", "pets");
        Directory.CreateDirectory(klasorYolu);

        var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
        var tamYol = Path.Combine(klasorYolu, dosyaAdi);

        await using (var stream = new FileStream(tamYol, FileMode.CreateNew))
        {
            await foto.CopyToAsync(stream);
        }

        return ServisSonucu<string>.Basari($"{FotoUrlPrefix}{dosyaAdi}");
    }

    private static async Task<bool> GorselImzasiGecerliMiAsync(IFormFile foto, string uzanti)
    {
        await using var stream = foto.OpenReadStream();
        var buffer = new byte[8];
        var toplamOkunan = 0;
        while (toplamOkunan < buffer.Length)
        {
            var adet = await stream.ReadAsync(buffer.AsMemory(toplamOkunan, buffer.Length - toplamOkunan));
            if (adet == 0)
            {
                break;
            }
            toplamOkunan += adet;
        }

        if (uzanti is ".jpg" or ".jpeg")
        {
            return toplamOkunan >= 3
                && buffer[0] == 0xFF
                && buffer[1] == 0xD8
                && buffer[2] == 0xFF;
        }

        if (uzanti == ".png")
        {
            return toplamOkunan >= PngImza.Length
                && buffer.AsSpan(0, PngImza.Length).SequenceEqual(PngImza);
        }

        return false;
    }

    private void FotoSil(string? fotoYolu)
    {
        if (string.IsNullOrWhiteSpace(fotoYolu) || !fotoYolu.StartsWith(FotoUrlPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var dosyaAdi = Path.GetFileName(fotoYolu);
        if (string.IsNullOrWhiteSpace(dosyaAdi))
        {
            return;
        }

        var tamYol = Path.Combine(_env.WebRootPath, "uploads", "pets", dosyaAdi);
        if (File.Exists(tamYol))
        {
            File.Delete(tamYol);
        }
    }
}

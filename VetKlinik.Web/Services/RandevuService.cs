using System.Globalization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IRandevuService
{
    Task<UygunSaatlerSonucuViewModel> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih, int? veterinerId = null);
    Task<List<RandevuVeterinerSecimViewModel>> HizmetIcinVeterinerleriGetirAsync(int hizmetId);
    Task<RandevuOlusturViewModel> OlusturFormuHazirlaAsync(string userId, RandevuOlusturViewModel? mevcut = null);
    Task<ServisSonucu<int>> OlusturAsync(string userId, RandevuOlusturViewModel model);

    Task<List<RandevuListeItemViewModel>> UyeRandevulariniGetirAsync(string userId);
    Task<RandevuDetayViewModel?> UyeDetayGetirAsync(int randevuId, string userId);
    Task<ServisSonucu> IptalEtAsync(int randevuId, string userId);

    Task<List<RandevuListeItemViewModel>> VeterinerRandevulariniGetirAsync(string vetUserId, RandevuDurum? durum = null);
    Task<RandevuDetayViewModel?> VeterinerDetayGetirAsync(int randevuId, string vetUserId);
    Task<ServisSonucu> OnaylaAsync(int randevuId, string userId, bool adminMi);
    Task<ServisSonucu> ReddetAsync(int randevuId, string redNedeni, string userId, bool adminMi);
    Task<ServisSonucu> MuayeneNotuEkleAsync(int randevuId, string muayeneNotu, string vetUserId);

    Task<AdminRandevuFiltreViewModel> TumRandevulariGetirAsync(RandevuDurum? durum = null, int? veterinerId = null);
    Task<RandevuDetayViewModel?> AdminDetayGetirAsync(int randevuId);
    Task<AdminRandevuDuzenleViewModel?> AdminFormIcinGetirAsync(int randevuId);
    Task AdminFormSecenekleriniDoldurAsync(AdminRandevuDuzenleViewModel model);
    Task<ServisSonucu> AdminGuncelleAsync(AdminRandevuDuzenleViewModel model);
    Task<ServisSonucu> AdminSilAsync(int randevuId);

    Task<ServisSonucu<UygunSaatlerYanitDto>> ApiUygunSaatleriGetirAsync(int hizmetId, DateTime tarih, int? veterinerId = null);
    Task<ServisSonucu<RandevuOlusturYanitDto>> ApiOlusturAsync(string userId, RandevuOlusturIstekDto dto);
    Task<ServisSonucu<RandevuOlusturYanitDto>> McpOlusturAsync(string userId, string hayvanAdi, int hizmetId, int veterinerId, string baslangicZamani);
}

public class RandevuService : IRandevuService
{
    private readonly AppDbContext _context;
    private readonly IEvcilHayvanService _evcilHayvanService;

    public RandevuService(AppDbContext context, IEvcilHayvanService evcilHayvanService)
    {
        _context = context;
        _evcilHayvanService = evcilHayvanService;
    }

    public async Task<UygunSaatlerSonucuViewModel> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih, int? veterinerId = null)
    {
        var sonuc = new UygunSaatlerSonucuViewModel();
        var secilenTarih = tarih.Date;

        if (secilenTarih < DateTime.Today)
        {
            sonuc.BilgiMesaji = "Geçmiş bir tarih için randevu saati seçilemez.";
            return sonuc;
        }

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet is null || !hizmet.Aktif)
        {
            sonuc.BilgiMesaji = "Seçilen hizmet bulunamadı veya aktif değil.";
            return sonuc;
        }

        sonuc.SureDakika = hizmet.SureDakika;

        if (veterinerId.HasValue)
        {
            var vetVarMi = await _context.Veterinerler.AnyAsync(v => v.Id == veterinerId.Value);
            if (!vetVarMi)
            {
                sonuc.BilgiMesaji = "Seçilen veteriner bulunamadı.";
                return sonuc;
            }
        }

        var veterinerQuery = _context.Veterinerler
            .Include(v => v.Klinik!)
                .ThenInclude(k => k.CalismaSaatleri)
            .Include(v => v.MusaitlikSaatleri)
            .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId));

        if (veterinerId.HasValue)
        {
            veterinerQuery = veterinerQuery.Where(v => v.Id == veterinerId.Value);
        }

        var veterinerler = await veterinerQuery
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        if (veterinerler.Count == 0)
        {
            sonuc.BilgiMesaji = veterinerId.HasValue
                ? "Seçilen veteriner bu hizmeti vermemektedir."
                : "Bu hizmeti veren aktif veteriner bulunmamaktadır.";
            return sonuc;
        }

        var vetIdleri = veterinerler.Select(v => v.Id).ToList();
        var gunBaslangic = secilenTarih;
        var gunBitis = secilenTarih.AddDays(1);

        var mevcutRandevular = await _context.Randevular
            .Where(r => vetIdleri.Contains(r.VeterinerId)
                && (r.Durum == RandevuDurum.Bekliyor || r.Durum == RandevuDurum.Onaylandi)
                && r.BaslangicZamani < gunBitis
                && r.BitisZamani > gunBaslangic)
            .Select(r => new { r.VeterinerId, r.BaslangicZamani, r.BitisZamani })
            .ToListAsync();

        var simdi = DateTime.Now;
        var adimDakika = hizmet.SureDakika < 15 ? Math.Max(5, hizmet.SureDakika) : 15;
        string? tekVetSorunMesaji = null;

        foreach (var vet in veterinerler)
        {
            var klinikSaati = vet.Klinik?.CalismaSaatleri
                .FirstOrDefault(c => c.Gun == secilenTarih.DayOfWeek);

            if (klinikSaati is null || klinikSaati.Kapali || !klinikSaati.Acilis.HasValue || !klinikSaati.Kapanis.HasValue || klinikSaati.Acilis.Value >= klinikSaati.Kapanis.Value)
            {
                tekVetSorunMesaji ??= "Klinik seçilen tarihte kapalıdır.";
                continue;
            }

            var gunMusaitlikleri = vet.MusaitlikSaatleri
                .Where(m => m.Gun == secilenTarih.DayOfWeek && m.Baslangic < m.Bitis)
                .OrderBy(m => m.Baslangic)
                .ToList();

            if (gunMusaitlikleri.Count == 0)
            {
                tekVetSorunMesaji ??= "Veterinerin seçilen gün için müsaitlik saati bulunmamaktadır.";
                continue;
            }

            var klinikAcilis = secilenTarih.Add(klinikSaati.Acilis.Value.ToTimeSpan());
            var klinikKapanis = secilenTarih.Add(klinikSaati.Kapanis.Value.ToTimeSpan());
            var vetRandevulari = mevcutRandevular
                .Where(r => r.VeterinerId == vet.Id)
                .ToList();

            var eklenenBaslangiclar = new HashSet<DateTime>();

            foreach (var musaitlik in gunMusaitlikleri)
            {
                var vetAcilis = secilenTarih.Add(musaitlik.Baslangic.ToTimeSpan());
                var vetKapanis = secilenTarih.Add(musaitlik.Bitis.ToTimeSpan());

                var pencereBaslangic = vetAcilis > klinikAcilis ? vetAcilis : klinikAcilis;
                var pencereBitis = vetKapanis < klinikKapanis ? vetKapanis : klinikKapanis;

                for (var baslangic = pencereBaslangic;
                    baslangic.AddMinutes(hizmet.SureDakika) <= pencereBitis;
                    baslangic = baslangic.AddMinutes(adimDakika))
                {
                    if (baslangic <= simdi)
                    {
                        continue;
                    }

                    if (!eklenenBaslangiclar.Add(baslangic))
                    {
                        continue;
                    }

                    var bitis = baslangic.AddMinutes(hizmet.SureDakika);
                    var cakisiyorMu = vetRandevulari.Any(r => baslangic < r.BitisZamani && bitis > r.BaslangicZamani);
                    if (cakisiyorMu)
                    {
                        continue;
                    }

                    sonuc.Saatler.Add(new UygunSaatOgesiViewModel
                    {
                        VeterinerId = vet.Id,
                        VeterinerAdSoyad = string.IsNullOrWhiteSpace(vet.Unvan) ? vet.AdSoyad : $"{vet.Unvan} {vet.AdSoyad}",
                        Baslangic = baslangic.ToString("HH:mm", CultureInfo.InvariantCulture),
                        Bitis = bitis.ToString("HH:mm", CultureInfo.InvariantCulture)
                    });
                }
            }
        }

        sonuc.Saatler = sonuc.Saatler
            .OrderBy(s => s.Baslangic)
            .ThenBy(s => s.VeterinerAdSoyad)
            .ToList();

        sonuc.Uygun = sonuc.Saatler.Count > 0;
        if (!sonuc.Uygun)
        {
            sonuc.BilgiMesaji = veterinerId.HasValue && tekVetSorunMesaji is not null
                ? tekVetSorunMesaji
                : "Seçilen tarih için uygun randevu saati bulunmamaktadır.";
        }

        return sonuc;
    }

    public async Task<List<RandevuVeterinerSecimViewModel>> HizmetIcinVeterinerleriGetirAsync(int hizmetId)
    {
        return await _context.Veterinerler
            .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
            .OrderBy(v => v.AdSoyad)
            .Select(v => new RandevuVeterinerSecimViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan
            })
            .ToListAsync();
    }

    public async Task<RandevuOlusturViewModel> OlusturFormuHazirlaAsync(string userId, RandevuOlusturViewModel? mevcut = null)
    {
        var model = mevcut ?? new RandevuOlusturViewModel { Tarih = DateTime.Today };

        model.Hayvanlar = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .OrderBy(e => e.Ad)
            .Select(e => new RandevuHayvanSecimViewModel
            {
                Id = e.Id,
                Ad = e.Ad,
                Tur = e.Tur
            })
            .ToListAsync();

        model.Hizmetler = await _context.Hizmetler
            .Where(h => h.Aktif)
            .OrderBy(h => h.Ad)
            .Select(h => new RandevuHizmetSecimViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret
            })
            .ToListAsync();

        if (model.HizmetId.HasValue)
        {
            model.Veterinerler = await HizmetIcinVeterinerleriGetirAsync(model.HizmetId.Value);

            if (model.VeterinerId.HasValue)
            {
                var saatSonucu = await UygunSaatleriGetirAsync(model.HizmetId.Value, model.Tarih, model.VeterinerId.Value);
                model.UygunSaatler = saatSonucu.Saatler;
            }
        }

        return model;
    }

    public async Task<ServisSonucu<int>> OlusturAsync(string userId, RandevuOlusturViewModel model)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<int>.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        if (!model.EvcilHayvanId.HasValue || !model.HizmetId.HasValue || !model.VeterinerId.HasValue)
        {
            return ServisSonucu<int>.Hata("Evcil hayvan, hizmet ve veteriner seçimleri zorunludur.");
        }

        if (!TimeOnly.TryParseExact(model.Saat?.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenSaat))
        {
            return ServisSonucu<int>.Hata("Geçerli bir randevu saati seçiniz.");
        }

        var baslangic = model.Tarih.Date.Add(secilenSaat.ToTimeSpan());

        var sonuc = await RandevuOlusturInternalAsync(
            userId,
            model.EvcilHayvanId.Value,
            model.HizmetId.Value,
            model.VeterinerId.Value,
            baslangic);

        if (!sonuc.Basarili)
        {
            return sonuc.Bulunamadi
                ? ServisSonucu<int>.BulunamadiHatasi(sonuc.Mesaj ?? "Kayıt bulunamadı.")
                : sonuc.Yetkisiz
                    ? ServisSonucu<int>.BulunamadiHatasi(sonuc.Mesaj ?? "Kayıt bulunamadı.")
                    : ServisSonucu<int>.Hata(sonuc.Mesaj ?? "Randevu oluşturulamadı.");
        }

        return ServisSonucu<int>.Basari(sonuc.Veri!.Id, "Randevu talebiniz oluşturuldu ve onay bekliyor.");
    }

    public async Task<ServisSonucu<UygunSaatlerYanitDto>> ApiUygunSaatleriGetirAsync(int hizmetId, DateTime tarih, int? veterinerId = null)
    {
        if (hizmetId <= 0)
        {
            return ServisSonucu<UygunSaatlerYanitDto>.Hata("Geçerli bir hizmet ID'si belirtilmelidir.");
        }

        if (tarih.Date < DateTime.Today)
        {
            return ServisSonucu<UygunSaatlerYanitDto>.Hata("Geçmiş bir tarih için uygun saat sorgulanamaz.");
        }

        var hizmetVarMi = await _context.Hizmetler.AnyAsync(h => h.Id == hizmetId && h.Aktif);
        if (!hizmetVarMi)
        {
            return ServisSonucu<UygunSaatlerYanitDto>.BulunamadiHatasi("Seçilen hizmet bulunamadı veya aktif değil.");
        }

        if (veterinerId.HasValue)
        {
            var vetVarMi = await _context.Veterinerler.AnyAsync(v => v.Id == veterinerId.Value);
            if (!vetVarMi)
            {
                return ServisSonucu<UygunSaatlerYanitDto>.BulunamadiHatasi("Seçilen veteriner bulunamadı.");
            }
        }

        var sonuc = await UygunSaatleriGetirAsync(hizmetId, tarih, veterinerId);
        var dto = new UygunSaatlerYanitDto
        {
            Uygun = sonuc.Uygun,
            BilgiMesaji = sonuc.BilgiMesaji,
            SureDakika = sonuc.SureDakika,
            Saatler = sonuc.Saatler.Select(s => new UygunSaatDto
            {
                VeterinerId = s.VeterinerId,
                VeterinerAdSoyad = s.VeterinerAdSoyad,
                Baslangic = s.Baslangic,
                Bitis = s.Bitis
            }).ToList()
        };

        return ServisSonucu<UygunSaatlerYanitDto>.Basari(dto);
    }

    public async Task<ServisSonucu<RandevuOlusturYanitDto>> ApiOlusturAsync(string userId, RandevuOlusturIstekDto dto)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<RandevuOlusturYanitDto>.YetkisizHatasi("Kullanıcı kimliği doğrulanamadı.");
        }

        if (!TimeOnly.TryParseExact(dto.Saat.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenSaat))
        {
            return ServisSonucu<RandevuOlusturYanitDto>.Hata("Saat HH:mm formatında olmalıdır.");
        }

        var baslangic = dto.Tarih.Date.Add(secilenSaat.ToTimeSpan());
        var sonuc = await RandevuOlusturInternalAsync(userId, dto.EvcilHayvanId, dto.HizmetId, dto.VeterinerId, baslangic);
        if (!sonuc.Basarili)
        {
            return new ServisSonucu<RandevuOlusturYanitDto>(
                false,
                null,
                sonuc.Mesaj,
                Bulunamadi: sonuc.Bulunamadi,
                Cakisma: sonuc.Cakisma,
                Yetkisiz: sonuc.Yetkisiz);
        }

        var randevu = sonuc.Veri!;
        return ServisSonucu<RandevuOlusturYanitDto>.Basari(RandevuYanitDtoOlustur(randevu));
    }

    public async Task<ServisSonucu<RandevuOlusturYanitDto>> McpOlusturAsync(
        string userId,
        string hayvanAdi,
        int hizmetId,
        int veterinerId,
        string baslangicZamani)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<RandevuOlusturYanitDto>.YetkisizHatasi("Kullanıcı kimliği doğrulanamadı.");
        }

        var hayvanSonucu = await _evcilHayvanService.SahibinHayvanIdisiniAdaGoreBulAsync(hayvanAdi, userId);
        if (!hayvanSonucu.Basarili)
        {
            return new ServisSonucu<RandevuOlusturYanitDto>(
                false,
                null,
                hayvanSonucu.Mesaj,
                Bulunamadi: hayvanSonucu.Bulunamadi,
                Yetkisiz: hayvanSonucu.Yetkisiz);
        }

        if (!BaslangicZamaniAyristir(baslangicZamani, out var parsedBaslangic))
        {
            return ServisSonucu<RandevuOlusturYanitDto>.Hata("Geçersiz tarih/saat formatı. Örnek: 2026-12-15 10:30");
        }

        var sonuc = await RandevuOlusturInternalAsync(userId, hayvanSonucu.Veri, hizmetId, veterinerId, parsedBaslangic);
        if (!sonuc.Basarili)
        {
            return new ServisSonucu<RandevuOlusturYanitDto>(
                false,
                null,
                sonuc.Mesaj,
                Bulunamadi: sonuc.Bulunamadi,
                Cakisma: sonuc.Cakisma,
                Yetkisiz: sonuc.Yetkisiz);
        }

        return ServisSonucu<RandevuOlusturYanitDto>.Basari(RandevuYanitDtoOlustur(sonuc.Veri!));
    }

    private static bool BaslangicZamaniAyristir(string? deger, out DateTime sonuc)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            sonuc = default;
            return false;
        }

        var metin = deger.Trim();
        return DateTime.TryParse(metin, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out sonuc)
            || DateTime.TryParse(metin, CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.AssumeLocal, out sonuc);
    }

    private static RandevuOlusturYanitDto RandevuYanitDtoOlustur(Randevu randevu) => new()
    {
        Id = randevu.Id,
        EvcilHayvanId = randevu.EvcilHayvanId,
        HizmetId = randevu.HizmetId,
        VeterinerId = randevu.VeterinerId,
        BaslangicZamani = randevu.BaslangicZamani,
        BitisZamani = randevu.BitisZamani,
        SureDakika = randevu.SureDakika,
        Ucret = randevu.Ucret,
        Durum = randevu.Durum.ToString(),
        Mesaj = "Randevu talebiniz oluşturuldu."
    };

    private async Task<ServisSonucu<Randevu>> RandevuOlusturInternalAsync(
        string userId,
        int evcilHayvanId,
        int hizmetId,
        int veterinerId,
        DateTime baslangic)
    {
        var dogrulama = await RandevuKurallariniDogrulaAsync(
            evcilHayvanId,
            hizmetId,
            veterinerId,
            baslangic,
            haricRandevuId: null,
            sahipUserId: userId);

        if (!dogrulama.Basarili)
        {
            return new ServisSonucu<Randevu>(
                false,
                null,
                dogrulama.Mesaj,
                Bulunamadi: dogrulama.Bulunamadi,
                Cakisma: dogrulama.Cakisma,
                Yetkisiz: dogrulama.Yetkisiz);
        }

        var hizmet = dogrulama.Veri!;
        var randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmet.Id,
            VeterinerId = veterinerId,
            BaslangicZamani = baslangic,
            BitisZamani = baslangic.AddMinutes(hizmet.SureDakika),
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurum.Bekliyor,
            OlusturmaZamani = DateTime.UtcNow
        };

        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();
        return ServisSonucu<Randevu>.Basari(randevu);
    }

    public async Task<List<RandevuListeItemViewModel>> UyeRandevulariniGetirAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return new List<RandevuListeItemViewModel>();
        }

        return await RandevuListeSorgusu()
            .Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId)
            .OrderByDescending(r => r.BaslangicZamani)
            .Select(r => ListeItemınaDonustur(r))
            .ToListAsync();
    }

    public async Task<RandevuDetayViewModel?> UyeDetayGetirAsync(int randevuId, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var randevu = await RandevuDetaySorgusu()
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId);

        return randevu is null ? null : DetayaDonustur(randevu);
    }

    public async Task<ServisSonucu> IptalEtAsync(int randevuId, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId);

        if (randevu is null)
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        if (randevu.Durum is not (RandevuDurum.Bekliyor or RandevuDurum.Onaylandi))
        {
            return ServisSonucu.Hata("Yalnızca 'Bekliyor' veya 'Onaylandı' durumundaki randevular iptal edilebilir.");
        }

        randevu.Durum = RandevuDurum.IptalEdildi;
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Randevunuz iptal edildi.");
    }

    public async Task<List<RandevuListeItemViewModel>> VeterinerRandevulariniGetirAsync(string vetUserId, RandevuDurum? durum = null)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return new List<RandevuListeItemViewModel>();
        }

        var query = RandevuListeSorgusu()
            .Where(r => r.Veteriner != null && r.Veteriner.ApplicationUserId == vetUserId);

        if (durum.HasValue)
        {
            query = query.Where(r => r.Durum == durum.Value);
        }

        return await query
            .OrderByDescending(r => r.BaslangicZamani)
            .Select(r => ListeItemınaDonustur(r))
            .ToListAsync();
    }

    public async Task<RandevuDetayViewModel?> VeterinerDetayGetirAsync(int randevuId, string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return null;
        }

        var randevu = await RandevuDetaySorgusu()
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.Veteriner != null && r.Veteriner.ApplicationUserId == vetUserId);

        return randevu is null ? null : DetayaDonustur(randevu);
    }

    public async Task<ServisSonucu> OnaylaAsync(int randevuId, string userId, bool adminMi)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu is null || (!adminMi && randevu.Veteriner?.ApplicationUserId != userId))
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        if (randevu.Durum != RandevuDurum.Bekliyor)
        {
            return ServisSonucu.Hata("Yalnızca 'Bekliyor' durumundaki randevular onaylanabilir.");
        }

        var cakisiyorMu = await _context.Randevular.AnyAsync(r =>
            r.Id != randevu.Id
            && r.VeterinerId == randevu.VeterinerId
            && r.Durum == RandevuDurum.Onaylandi
            && randevu.BaslangicZamani < r.BitisZamani
            && randevu.BitisZamani > r.BaslangicZamani);

        if (cakisiyorMu)
        {
            return ServisSonucu.Hata("Bu saat aralığında onaylanmış başka bir randevu bulunduğu için onaylanamadı.");
        }

        randevu.Durum = RandevuDurum.Onaylandi;
        randevu.RedNedeni = null;
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Randevu onaylandı.");
    }

    public async Task<ServisSonucu> ReddetAsync(int randevuId, string redNedeni, string userId, bool adminMi)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu is null || (!adminMi && randevu.Veteriner?.ApplicationUserId != userId))
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        if (randevu.Durum is not (RandevuDurum.Bekliyor or RandevuDurum.Onaylandi))
        {
            return ServisSonucu.Hata("Tamamlanmış, iptal edilmiş veya zaten reddedilmiş randevular reddedilemez.");
        }

        if (string.IsNullOrWhiteSpace(redNedeni))
        {
            return ServisSonucu.Hata("Red nedeni belirtilmelidir.");
        }

        randevu.Durum = RandevuDurum.Reddedildi;
        randevu.RedNedeni = redNedeni.Trim();
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Randevu reddedildi.");
    }

    public async Task<ServisSonucu> MuayeneNotuEkleAsync(int randevuId, string muayeneNotu, string vetUserId)
    {
        if (string.IsNullOrWhiteSpace(vetUserId))
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId && r.Veteriner != null && r.Veteriner.ApplicationUserId == vetUserId);

        if (randevu is null)
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        if (randevu.Durum != RandevuDurum.Onaylandi)
        {
            return ServisSonucu.Hata("Muayene notu yalnızca 'Onaylandı' durumundaki randevular için girilebilir.");
        }

        if (string.IsNullOrWhiteSpace(muayeneNotu))
        {
            return ServisSonucu.Hata("Muayene notu boş bırakılamaz.");
        }

        randevu.MuayeneNotu = muayeneNotu.Trim();
        randevu.Durum = RandevuDurum.Tamamlandi;
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Muayene notu kaydedildi ve randevu tamamlandı.");
    }

    public async Task<AdminRandevuFiltreViewModel> TumRandevulariGetirAsync(RandevuDurum? durum = null, int? veterinerId = null)
    {
        var query = RandevuListeSorgusu();

        if (durum.HasValue)
        {
            query = query.Where(r => r.Durum == durum.Value);
        }

        if (veterinerId.HasValue)
        {
            query = query.Where(r => r.VeterinerId == veterinerId.Value);
        }

        var randevular = await query
            .OrderByDescending(r => r.BaslangicZamani)
            .Select(r => ListeItemınaDonustur(r))
            .ToListAsync();

        var veterinerler = await _context.Veterinerler
            .OrderBy(v => v.AdSoyad)
            .Select(v => new SecimOgesiViewModel
            {
                Id = v.Id,
                Ad = string.IsNullOrWhiteSpace(v.Unvan) ? v.AdSoyad : $"{v.Unvan} {v.AdSoyad}"
            })
            .ToListAsync();

        return new AdminRandevuFiltreViewModel
        {
            Durum = durum,
            VeterinerId = veterinerId,
            Randevular = randevular,
            Veterinerler = veterinerler
        };
    }

    public async Task<RandevuDetayViewModel?> AdminDetayGetirAsync(int randevuId)
    {
        var randevu = await RandevuDetaySorgusu()
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        return randevu is null ? null : DetayaDonustur(randevu);
    }

    public async Task<AdminRandevuDuzenleViewModel?> AdminFormIcinGetirAsync(int randevuId)
    {
        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan!)
                .ThenInclude(e => e.Sahip)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu is null)
        {
            return null;
        }

        var model = new AdminRandevuDuzenleViewModel
        {
            Id = randevu.Id,
            EvcilHayvanId = randevu.EvcilHayvanId,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,
            Tarih = randevu.BaslangicZamani.Date,
            Saat = randevu.BaslangicZamani.ToString("HH:mm", CultureInfo.InvariantCulture),
            Durum = randevu.Durum,
            RedNedeni = randevu.RedNedeni,
            MuayeneNotu = randevu.MuayeneNotu,
            SahipAdSoyad = randevu.EvcilHayvan?.Sahip?.AdSoyad ?? string.Empty,
            SureDakika = randevu.SureDakika,
            Ucret = randevu.Ucret
        };

        await AdminFormSecenekleriniDoldurAsync(model);
        return model;
    }

    public async Task AdminFormSecenekleriniDoldurAsync(AdminRandevuDuzenleViewModel model)
    {
        model.Hayvanlar = await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .OrderBy(e => e.Ad)
            .Select(e => new SecimOgesiViewModel
            {
                Id = e.Id,
                Ad = e.Sahip != null ? $"{e.Ad} ({e.Tur} - {e.Sahip.AdSoyad})" : $"{e.Ad} ({e.Tur})"
            })
            .ToListAsync();

        model.Hizmetler = await _context.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new RandevuHizmetSecimViewModel
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret
            })
            .ToListAsync();

        model.Veterinerler = await _context.Veterinerler
            .OrderBy(v => v.AdSoyad)
            .Select(v => new RandevuVeterinerSecimViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Unvan = v.Unvan
            })
            .ToListAsync();
    }

    public async Task<ServisSonucu> AdminGuncelleAsync(AdminRandevuDuzenleViewModel model)
    {
        var randevu = await _context.Randevular.FindAsync(model.Id);
        if (randevu is null)
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        if (!TimeOnly.TryParseExact(model.Saat?.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenSaat))
        {
            return ServisSonucu.Hata("Saat HH:mm formatında olmalıdır.");
        }

        if (model.Durum == RandevuDurum.Reddedildi && string.IsNullOrWhiteSpace(model.RedNedeni))
        {
            return ServisSonucu.Hata("Reddedildi durumu için red nedeni girilmelidir.");
        }

        var yeniBaslangic = model.Tarih.Date.Add(secilenSaat.ToTimeSpan());
        var zamanVeyaAtamaDegisti = randevu.EvcilHayvanId != model.EvcilHayvanId
            || randevu.HizmetId != model.HizmetId
            || randevu.VeterinerId != model.VeterinerId
            || randevu.BaslangicZamani != yeniBaslangic;

        var hizmet = await _context.Hizmetler.FindAsync(model.HizmetId);
        if (hizmet is null)
        {
            return ServisSonucu.Hata("Seçilen hizmet bulunamadı.");
        }

        if (zamanVeyaAtamaDegisti || model.Durum is RandevuDurum.Bekliyor or RandevuDurum.Onaylandi)
        {
            var aktifDurumaAliniyor = model.Durum is RandevuDurum.Bekliyor or RandevuDurum.Onaylandi;
            var dogrulama = await RandevuKurallariniDogrulaAsync(
                model.EvcilHayvanId,
                model.HizmetId,
                model.VeterinerId,
                yeniBaslangic,
                haricRandevuId: randevu.Id,
                sahipUserId: null,
                gecmisTarihKontrolEt: zamanVeyaAtamaDegisti && aktifDurumaAliniyor,
                cakismaKontrolEt: aktifDurumaAliniyor,
                musaitlikKontrolEt: zamanVeyaAtamaDegisti);

            if (!dogrulama.Basarili)
            {
                return ServisSonucu.Hata(dogrulama.Mesaj ?? "Randevu güncellenemedi.");
            }
        }

        var sureDakika = randevu.HizmetId == model.HizmetId ? randevu.SureDakika : hizmet.SureDakika;
        var ucret = randevu.HizmetId == model.HizmetId ? randevu.Ucret : hizmet.Ucret;

        randevu.EvcilHayvanId = model.EvcilHayvanId;
        randevu.HizmetId = model.HizmetId;
        randevu.VeterinerId = model.VeterinerId;
        randevu.BaslangicZamani = yeniBaslangic;
        randevu.BitisZamani = yeniBaslangic.AddMinutes(sureDakika);
        randevu.SureDakika = sureDakika;
        randevu.Ucret = ucret;
        randevu.Durum = model.Durum;
        randevu.RedNedeni = model.Durum == RandevuDurum.Reddedildi
            ? model.RedNedeni?.Trim()
            : null;
        randevu.MuayeneNotu = string.IsNullOrWhiteSpace(model.MuayeneNotu)
            ? null
            : model.MuayeneNotu.Trim();

        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Randevu bilgileri güncellendi.");
    }

    public async Task<ServisSonucu> AdminSilAsync(int randevuId)
    {
        var randevu = await _context.Randevular.FindAsync(randevuId);
        if (randevu is null)
        {
            return ServisSonucu.BulunamadiHatasi("Randevu bulunamadı.");
        }

        _context.Randevular.Remove(randevu);
        await _context.SaveChangesAsync();
        return ServisSonucu.Basari("Randevu kaydı silindi.");
    }

    private async Task<ServisSonucu<Hizmet>> RandevuKurallariniDogrulaAsync(
        int evcilHayvanId,
        int hizmetId,
        int veterinerId,
        DateTime baslangic,
        int? haricRandevuId,
        string? sahipUserId,
        bool gecmisTarihKontrolEt = true,
        bool cakismaKontrolEt = true,
        bool musaitlikKontrolEt = true)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Where(e => e.Id == evcilHayvanId)
            .Select(e => new { e.Id, e.SahipId })
            .FirstOrDefaultAsync();

        if (hayvan is null)
        {
            return ServisSonucu<Hizmet>.BulunamadiHatasi("Seçilen evcil hayvan bulunamadı.");
        }

        if (!string.IsNullOrWhiteSpace(sahipUserId) && hayvan.SahipId != sahipUserId)
        {
            return ServisSonucu<Hizmet>.YetkisizHatasi("Seçilen evcil hayvan size ait değil.");
        }

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet is null || (sahipUserId is not null && !hizmet.Aktif))
        {
            return ServisSonucu<Hizmet>.Hata("Seçilen hizmet bulunamadı veya aktif değil.");
        }

        var veteriner = await _context.Veterinerler
            .Include(v => v.Klinik!)
                .ThenInclude(k => k.CalismaSaatleri)
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.MusaitlikSaatleri)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);

        if (veteriner is null)
        {
            return ServisSonucu<Hizmet>.Hata("Seçilen veteriner bulunamadı.");
        }

        var hizmetiVeriyorMu = veteriner.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId);
        if (!hizmetiVeriyorMu)
        {
            return ServisSonucu<Hizmet>.Hata("Seçilen veteriner bu hizmeti vermemektedir.");
        }

        if (gecmisTarihKontrolEt && baslangic <= DateTime.Now)
        {
            return ServisSonucu<Hizmet>.Hata("Geçmiş tarih veya saate randevu alınamaz.");
        }

        var bitis = baslangic.AddMinutes(hizmet.SureDakika);

        if (musaitlikKontrolEt)
        {
            var klinikSaati = veteriner.Klinik?.CalismaSaatleri
                .FirstOrDefault(c => c.Gun == baslangic.DayOfWeek);

            if (klinikSaati is null || klinikSaati.Kapali || !klinikSaati.Acilis.HasValue || !klinikSaati.Kapanis.HasValue)
            {
                return ServisSonucu<Hizmet>.Hata("Klinik seçilen tarihte kapalıdır.");
            }

            var klinikAcilis = baslangic.Date.Add(klinikSaati.Acilis.Value.ToTimeSpan());
            var klinikKapanis = baslangic.Date.Add(klinikSaati.Kapanis.Value.ToTimeSpan());

            if (baslangic < klinikAcilis || bitis > klinikKapanis)
            {
                return ServisSonucu<Hizmet>.Hata("Seçilen randevu saati kliniğin çalışma saatleri dışındadır.");
            }

            var musaitMi = veteriner.MusaitlikSaatleri.Any(m =>
                m.Gun == baslangic.DayOfWeek
                && baslangic.Date.Add(m.Baslangic.ToTimeSpan()) <= baslangic
                && baslangic.Date.Add(m.Bitis.ToTimeSpan()) >= bitis);

            if (!musaitMi)
            {
                return ServisSonucu<Hizmet>.Hata("Veteriner seçilen gün ve saat aralığında müsait değildir.");
            }
        }

        if (cakismaKontrolEt)
        {
            var vetCakismaVarMi = await _context.Randevular.AnyAsync(r =>
                (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value)
                && r.VeterinerId == veterinerId
                && (r.Durum == RandevuDurum.Bekliyor || r.Durum == RandevuDurum.Onaylandi)
                && baslangic < r.BitisZamani
                && bitis > r.BaslangicZamani);

            if (vetCakismaVarMi)
            {
                return ServisSonucu<Hizmet>.CakismaHatasi("Seçilen saat aralığı veterinerin başka bir randevusuyla çakışmaktadır.");
            }

            var hayvanCakismaVarMi = await _context.Randevular.AnyAsync(r =>
                (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value)
                && r.EvcilHayvanId == evcilHayvanId
                && (r.Durum == RandevuDurum.Bekliyor || r.Durum == RandevuDurum.Onaylandi)
                && baslangic < r.BitisZamani
                && bitis > r.BaslangicZamani);

            if (hayvanCakismaVarMi)
            {
                return ServisSonucu<Hizmet>.CakismaHatasi("Evcil hayvanınız için bu saat aralığında zaten bir randevu bulunmaktadır.");
            }
        }

        return ServisSonucu<Hizmet>.Basari(hizmet);
    }

    private IQueryable<Randevu> RandevuListeSorgusu() => _context.Randevular
        .Include(r => r.EvcilHayvan!)
            .ThenInclude(e => e.Sahip)
        .Include(r => r.Hizmet)
        .Include(r => r.Veteriner);

    private IQueryable<Randevu> RandevuDetaySorgusu() => RandevuListeSorgusu();

    private static RandevuListeItemViewModel ListeItemınaDonustur(Randevu r) => new()
    {
        Id = r.Id,
        EvcilHayvanId = r.EvcilHayvanId,
        EvcilHayvanAd = r.EvcilHayvan?.Ad ?? string.Empty,
        EvcilHayvanTur = r.EvcilHayvan?.Tur ?? string.Empty,
        HizmetAd = r.Hizmet?.Ad ?? string.Empty,
        VeterinerId = r.VeterinerId,
        VeterinerAdSoyad = r.Veteriner?.AdSoyad ?? string.Empty,
        VeterinerUnvan = r.Veteriner?.Unvan,
        SahipAdSoyad = r.EvcilHayvan?.Sahip?.AdSoyad ?? string.Empty,
        SahipTelefon = r.EvcilHayvan?.Sahip?.Telefon,
        BaslangicZamani = r.BaslangicZamani,
        BitisZamani = r.BitisZamani,
        SureDakika = r.SureDakika,
        Ucret = r.Ucret,
        Durum = r.Durum,
        RedNedeni = r.RedNedeni,
        MuayeneNotu = r.MuayeneNotu
    };

    private static RandevuDetayViewModel DetayaDonustur(Randevu r) => new()
    {
        Id = r.Id,
        EvcilHayvanId = r.EvcilHayvanId,
        EvcilHayvanAd = r.EvcilHayvan?.Ad ?? string.Empty,
        EvcilHayvanTur = r.EvcilHayvan?.Tur ?? string.Empty,
        EvcilHayvanIrk = r.EvcilHayvan?.Irk,
        HizmetAd = r.Hizmet?.Ad ?? string.Empty,
        VeterinerId = r.VeterinerId,
        VeterinerAdSoyad = r.Veteriner?.AdSoyad ?? string.Empty,
        VeterinerUnvan = r.Veteriner?.Unvan,
        SahipAdSoyad = r.EvcilHayvan?.Sahip?.AdSoyad ?? string.Empty,
        SahipTelefon = r.EvcilHayvan?.Sahip?.Telefon,
        SahipEmail = r.EvcilHayvan?.Sahip?.Email,
        BaslangicZamani = r.BaslangicZamani,
        BitisZamani = r.BitisZamani,
        SureDakika = r.SureDakika,
        Ucret = r.Ucret,
        Durum = r.Durum,
        RedNedeni = r.RedNedeni,
        MuayeneNotu = r.MuayeneNotu,
        OlusturmaZamani = r.OlusturmaZamani
    };
}

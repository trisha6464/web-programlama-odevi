using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Services;

public interface IRaporService
{
    Task<ServisSonucu<HizmetCiroRaporuYanitDto>> HizmetCiroRaporuGetirAsync(DateTime? baslangic, DateTime? bitis);
}

public class RaporService : IRaporService
{
    private readonly AppDbContext _context;

    public RaporService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServisSonucu<HizmetCiroRaporuYanitDto>> HizmetCiroRaporuGetirAsync(DateTime? baslangic, DateTime? bitis)
    {
        if (baslangic.HasValue && bitis.HasValue && baslangic.Value.Date > bitis.Value.Date)
        {
            return ServisSonucu<HizmetCiroRaporuYanitDto>.Hata("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
        }

        var query = _context.Randevular
            .Where(r => r.Durum == RandevuDurum.Onaylandi || r.Durum == RandevuDurum.Tamamlandi);

        if (baslangic.HasValue)
        {
            var baslangicTarihi = baslangic.Value.Date;
            query = query.Where(r => r.BaslangicZamani >= baslangicTarihi);
        }

        if (bitis.HasValue)
        {
            var bitisSiniri = bitis.Value.Date.AddDays(1);
            query = query.Where(r => r.BaslangicZamani < bitisSiniri);
        }

        var satirlar = await query
            .GroupBy(r => new
            {
                r.HizmetId,
                HizmetAd = r.Hizmet != null ? r.Hizmet.Ad : "Bilinmeyen Hizmet"
            })
            .Select(g => new HizmetCiroRaporSatiriDto
            {
                HizmetId = g.Key.HizmetId,
                HizmetAd = g.Key.HizmetAd,
                RandevuSayisi = g.Count(),
                TamamlananSayisi = g.Sum(r => r.Durum == RandevuDurum.Tamamlandi ? 1 : 0),
                OnayliSayisi = g.Sum(r => r.Durum == RandevuDurum.Onaylandi ? 1 : 0),
                ToplamCiro = g.Sum(r => r.Ucret)
            })
            .OrderByDescending(s => s.ToplamCiro)
            .ThenBy(s => s.HizmetAd)
            .ToListAsync();

        var yanit = new HizmetCiroRaporuYanitDto
        {
            Baslangic = baslangic?.Date,
            Bitis = bitis?.Date,
            ToplamRandevu = satirlar.Sum(s => s.RandevuSayisi),
            ToplamCiro = satirlar.Sum(s => s.ToplamCiro),
            Hizmetler = satirlar
        };

        return ServisSonucu<HizmetCiroRaporuYanitDto>.Basari(yanit);
    }
}

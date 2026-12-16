using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Mcp;

[McpServerToolType]
public class VetMcpTools
{
    private static readonly JsonSerializerOptions JsonAyarlari = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IRandevuService _randevuService;
    private readonly IEvcilHayvanService _evcilHayvanService;

    public VetMcpTools(
        IHttpContextAccessor httpContextAccessor,
        IRandevuService randevuService,
        IEvcilHayvanService evcilHayvanService)
    {
        _httpContextAccessor = httpContextAccessor;
        _randevuService = randevuService;
        _evcilHayvanService = evcilHayvanService;
    }

    [McpServerTool(Name = "uygun_saatler", ReadOnly = true)]
    [Description("Seçilen hizmet ve tarih (yyyy-MM-dd) için uygun randevu saatlerini listeler. İsteğe bağlı olarak veterinerId ile filtrelenebilir.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmet ID")] int hizmetId,
        [Description("Randevu tarihi (örn. 2026-12-15)")] string tarih,
        [Description("İsteğe bağlı veteriner ID")] int? veterinerId = null)
    {
        if (!TarihAyristir(tarih, out var parsedTarih))
        {
            return "Geçersiz tarih formatı. Örnek: 2026-12-15";
        }

        var sonuc = await _randevuService.ApiUygunSaatleriGetirAsync(hizmetId, parsedTarih, veterinerId);
        if (!sonuc.Basarili)
        {
            return sonuc.Mesaj ?? "Uygun saatler sorgulanamadı.";
        }

        return JsonSerializer.Serialize(sonuc.Veri, JsonAyarlari);
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
    [Description("Yalnızca giriş yapan kullanıcının evcil hayvanları arasında hayvan adına göre geçmiş ve yaklaşan aşı takvimini getirir.")]
    public async Task<string> AsiTakvimi(
        [Description("Evcil hayvanın adı")] string hayvanAdi)
    {
        var userId = AktifKullaniciIdGetir();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return "Yetkisiz erişim: Kullanıcı kimliği doğrulanamadı.";
        }

        var sonuc = await _evcilHayvanService.AdaGoreAsiTakvimiGetirAsync(hayvanAdi, userId);
        if (!sonuc.Basarili)
        {
            return sonuc.Mesaj ?? "Aşı takvimi getirilemedi.";
        }

        return JsonSerializer.Serialize(sonuc.Veri, JsonAyarlari);
    }

    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false)]
    [Description("Giriş yapan kullanıcının evcil hayvanı için 'Bekliyor' durumunda yeni randevu oluşturur. Çakışma veya kural ihlali durumunda nedenini metin olarak döndürür.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvanın adı")] string hayvanAdi,
        [Description("Hizmet ID")] int hizmetId,
        [Description("Veteriner ID")] int veterinerId,
        [Description("Randevu başlangıç tarihi ve saati (örn. 2026-12-15 10:30)")] string baslangicZamani)
    {
        var userId = AktifKullaniciIdGetir();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return "Yetkisiz erişim: Kullanıcı kimliği doğrulanamadı.";
        }

        var sonuc = await _randevuService.McpOlusturAsync(userId, hayvanAdi, hizmetId, veterinerId, baslangicZamani);
        if (!sonuc.Basarili)
        {
            return sonuc.Mesaj ?? "Randevu oluşturulamadı.";
        }

        return JsonSerializer.Serialize(sonuc.Veri, JsonAyarlari);
    }

    [McpServerTool(Name = "randevularim", ReadOnly = true)]
    [Description("Giriş yapan kullanıcının kendi evcil hayvanlarına ait tüm randevuları listeler.")]
    public async Task<string> Randevularim()
    {
        var userId = AktifKullaniciIdGetir();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return "Yetkisiz erişim: Kullanıcı kimliği doğrulanamadı.";
        }

        var randevular = await _randevuService.UyeRandevulariniGetirAsync(userId);
        var ozetListe = randevular.Select(r => new
        {
            r.Id,
            r.EvcilHayvanId,
            r.EvcilHayvanAd,
            r.EvcilHayvanTur,
            r.HizmetAd,
            r.VeterinerId,
            Veteriner = string.IsNullOrWhiteSpace(r.VeterinerUnvan) ? r.VeterinerAdSoyad : $"{r.VeterinerUnvan} {r.VeterinerAdSoyad}",
            BaslangicZamani = r.BaslangicZamani.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            BitisZamani = r.BitisZamani.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            r.SureDakika,
            r.Ucret,
            Durum = RandevuDurumYardimcisi.Metin(r.Durum),
            r.RedNedeni,
            r.MuayeneNotu
        });

        return JsonSerializer.Serialize(ozetListe, JsonAyarlari);
    }

    private string? AktifKullaniciIdGetir()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private static bool TarihAyristir(string? deger, out DateTime sonuc)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            sonuc = default;
            return false;
        }

        var metin = deger.Trim();
        return DateTime.TryParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out sonuc)
            || DateTime.TryParse(metin, CultureInfo.InvariantCulture, DateTimeStyles.None, out sonuc)
            || DateTime.TryParse(metin, CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out sonuc);
    }
}

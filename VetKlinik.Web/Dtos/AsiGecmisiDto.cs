namespace VetKlinik.Web.Dtos;

public class AsiGecmisiKayitDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public int? KalanGun { get; set; }
}

public class HayvanAsiGecmisiYanitDto
{
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public List<AsiGecmisiKayitDto> GecmisAsilar { get; set; } = new();
    public List<AsiGecmisiKayitDto> YaklasanAsilar { get; set; } = new();
    public List<AsiGecmisiKayitDto> TumAsilar { get; set; } = new();
}

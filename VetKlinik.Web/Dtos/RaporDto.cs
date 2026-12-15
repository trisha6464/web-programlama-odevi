namespace VetKlinik.Web.Dtos;

public class HizmetCiroRaporSatiriDto
{
    public int HizmetId { get; set; }
    public string HizmetAd { get; set; } = string.Empty;
    public int RandevuSayisi { get; set; }
    public int TamamlananSayisi { get; set; }
    public int OnayliSayisi { get; set; }
    public decimal ToplamCiro { get; set; }
}

public class HizmetCiroRaporuYanitDto
{
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public int ToplamRandevu { get; set; }
    public decimal ToplamCiro { get; set; }
    public List<HizmetCiroRaporSatiriDto> Hizmetler { get; set; } = new();
}

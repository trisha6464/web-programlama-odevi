namespace VetKlinik.Web.Dtos;

public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string? Aciklama { get; set; }
}

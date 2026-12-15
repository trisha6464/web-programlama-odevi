namespace VetKlinik.Web.Dtos;

public class VeterinerOzetDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public string KlinikAdi { get; set; } = string.Empty;
    public List<string> Uzmanliklar { get; set; } = new();
    public List<string> Hizmetler { get; set; } = new();
}

public class VeterinerHizmetBilgiDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class MusaitlikSaatiDto
{
    public string Gun { get; set; } = string.Empty;
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}

public class VeterinerDetayDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }
    public string KlinikAdi { get; set; } = string.Empty;
    public string KlinikAdres { get; set; } = string.Empty;
    public List<string> Uzmanliklar { get; set; } = new();
    public List<VeterinerHizmetBilgiDto> Hizmetler { get; set; } = new();
    public List<MusaitlikSaatiDto> MusaitlikSaatleri { get; set; } = new();
}

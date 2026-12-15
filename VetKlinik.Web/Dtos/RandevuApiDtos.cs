using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Dtos;

public class UygunSaatDto
{
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string Baslangic { get; set; } = string.Empty;
    public string Bitis { get; set; } = string.Empty;
}

public class UygunSaatlerYanitDto
{
    public bool Uygun { get; set; }
    public string? BilgiMesaji { get; set; }
    public int SureDakika { get; set; }
    public List<UygunSaatDto> Saatler { get; set; } = new();
}

public class RandevuOlusturIstekDto
{
    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir evcil hayvan ID'si giriniz.")]
    public int EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hizmet ID'si giriniz.")]
    public int HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner ID'si giriniz.")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih zorunludur.")]
    public DateTime Tarih { get; set; }

    [Required(ErrorMessage = "Saat zorunludur.")]
    [RegularExpression(@"^\d{2}:\d{2}$", ErrorMessage = "Saat HH:mm formatında olmalıdır (örn. 10:30).")]
    public string Saat { get; set; } = string.Empty;
}

public class RandevuOlusturYanitDto
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public int HizmetId { get; set; }
    public int VeterinerId { get; set; }
    public DateTime BaslangicZamani { get; set; }
    public DateTime BitisZamani { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
}

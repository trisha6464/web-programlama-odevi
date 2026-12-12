using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class HizmetFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Süre zorunludur.")]
    [Range(5, 480, ErrorMessage = "Hizmet süresi 5 ile 480 dakika arasında olmalıdır.")]
    [Display(Name = "Süre (Dakika)")]
    public int SureDakika { get; set; } = 30;

    [Required(ErrorMessage = "Ücret zorunludur.")]
    [Range(0, 1000000, ErrorMessage = "Ücret 0 veya daha büyük olmalıdır.")]
    [Display(Name = "Ücret (TL)")]
    public decimal Ucret { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;
}

public class HizmetListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string? Aciklama { get; set; }
    public bool Aktif { get; set; }
    public int VeterinerSayisi { get; set; }
    public int RandevuSayisi { get; set; }
}

using System.ComponentModel.DataAnnotations;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class AdminRandevuFiltreViewModel
{
    public RandevuDurum? Durum { get; set; }
    public int? VeterinerId { get; set; }
    public List<RandevuListeItemViewModel> Randevular { get; set; } = new();
    public List<SecimOgesiViewModel> Veterinerler { get; set; } = new();
}

public class AdminRandevuDuzenleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime Tarih { get; set; }

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    [RegularExpression(@"^\d{2}:\d{2}$", ErrorMessage = "Saat HH:mm formatında olmalıdır.")]
    [Display(Name = "Başlangıç Saati")]
    public string Saat { get; set; } = string.Empty;

    [Required(ErrorMessage = "Durum seçimi zorunludur.")]
    [Display(Name = "Durum")]
    public RandevuDurum Durum { get; set; }

    [StringLength(500, ErrorMessage = "Red nedeni en fazla 500 karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string? RedNedeni { get; set; }

    [StringLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }

    public string SahipAdSoyad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public List<SecimOgesiViewModel> Hayvanlar { get; set; } = new();
    public List<RandevuHizmetSecimViewModel> Hizmetler { get; set; } = new();
    public List<RandevuVeterinerSecimViewModel> Veterinerler { get; set; } = new();
}

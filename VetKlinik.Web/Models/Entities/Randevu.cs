using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class Randevu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Required(ErrorMessage = "Başlangıç zamanı zorunludur.")]
    [Display(Name = "Başlangıç Zamanı")]
    public DateTime BaslangicZamani { get; set; }

    [Required(ErrorMessage = "Bitiş zamanı zorunludur.")]
    [Display(Name = "Bitiş Zamanı")]
    public DateTime BitisZamani { get; set; }

    [Required]
    [Display(Name = "Süre (Dakika)")]
    public int SureDakika { get; set; }

    [Required]
    [Display(Name = "Ücret")]
    public decimal Ucret { get; set; }

    [Display(Name = "Durum")]
    public RandevuDurum Durum { get; set; } = RandevuDurum.Bekliyor;

    [StringLength(500, ErrorMessage = "Red nedeni en fazla 500 karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string? RedNedeni { get; set; }

    [StringLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }

    [Display(Name = "Oluşturma Zamanı")]
    public DateTime OlusturmaZamani { get; set; } = DateTime.UtcNow;
}

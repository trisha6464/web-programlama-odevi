using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Sahip")]
    public string SahipId { get; set; } = string.Empty;
    public ApplicationUser? Sahip { get; set; }

    [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Irk en fazla 100 karakter olabilir.")]
    [Display(Name = "Irk")]
    public string? Irk { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Range(0.01, 500, ErrorMessage = "Kilo 0.01 ile 500 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public double? Kilo { get; set; }

    [StringLength(300, ErrorMessage = "Fotoğraf yolu en fazla 300 karakter olabilir.")]
    [Display(Name = "Fotoğraf")]
    public string? FotoYolu { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using VetKlinik.Web.Models.Validation;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class SahipSecimViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
}

public class AdminEvcilHayvanListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
    public string? FotoYolu { get; set; }
    public string SahipId { get; set; } = string.Empty;
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipEmail { get; set; }
    public int AsiSayisi { get; set; }
    public int YaklasanAsiSayisi { get; set; }
    public int GecmisAsiSayisi { get; set; }
}

public class AdminEvcilHayvanFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Sahip seçimi zorunludur.")]
    [Display(Name = "Sahip")]
    public string SahipId { get; set; } = string.Empty;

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
    [BugunVeyaGecmisTarih(ErrorMessage = "Doğum tarihi bugünden ileri bir tarih olamaz.")]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Range(0.01, 500, ErrorMessage = "Kilo 0.01 ile 500 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public double? Kilo { get; set; }

    [Display(Name = "Mevcut Fotoğraf")]
    public string? MevcutFotoYolu { get; set; }

    [Display(Name = "Mevcut fotoğrafı kaldır")]
    public bool FotografiKaldir { get; set; }

    [Display(Name = "Fotoğraf (JPG / PNG, maks. 2 MB)")]
    public IFormFile? Foto { get; set; }

    public List<SahipSecimViewModel> Sahipler { get; set; } = new();
}

public class AdminEvcilHayvanDetayViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
    public string? FotoYolu { get; set; }
    public string SahipId { get; set; } = string.Empty;
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipEmail { get; set; }
    public List<AsiKaydiListeItemViewModel> Asilar { get; set; } = new();
}

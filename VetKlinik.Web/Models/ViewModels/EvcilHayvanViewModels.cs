using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using VetKlinik.Web.Models.Validation;

namespace VetKlinik.Web.Models.ViewModels;

public enum AsiDozDurumu
{
    Yok = 0,
    Gecmis = 1,
    Yaklasan = 2,
    Guncel = 3
}

public class EvcilHayvanListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
    public string? FotoYolu { get; set; }
    public int AsiSayisi { get; set; }
    public int YaklasanAsiSayisi { get; set; }
    public int GecmisAsiSayisi { get; set; }
}

public class EvcilHayvanFormViewModel
{
    public int Id { get; set; }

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
}

public class EvcilHayvanDetayViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
    public string? FotoYolu { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public List<AsiKaydiListeItemViewModel> Asilar { get; set; } = new();
}

public class AsiKaydiListeItemViewModel
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
    public AsiDozDurumu Durum { get; set; }
    public int? KalanGun { get; set; }
}

public class AsiKaydiFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    public int EvcilHayvanId { get; set; }

    public string EvcilHayvanAd { get; set; } = string.Empty;

    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Aşı adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [DataType(DataType.Date)]
    [BugunVeyaGecmisTarih(ErrorMessage = "Aşının yapıldığı tarih bugünden ileri bir tarih olamaz.")]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime YapildigiTarih { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [SonrakiTarih(nameof(YapildigiTarih), ErrorMessage = "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.")]
    [Display(Name = "Sonraki Doz Tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; }
}

public class VeterinerHastaListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string? Irk { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
    public string? FotoYolu { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
    public int AsiSayisi { get; set; }
    public int YaklasanAsiSayisi { get; set; }
    public int GecmisAsiSayisi { get; set; }
    public int RandevuSayisi { get; set; }
}

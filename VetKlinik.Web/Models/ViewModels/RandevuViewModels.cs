using System.ComponentModel.DataAnnotations;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.Validation;

namespace VetKlinik.Web.Models.ViewModels;

public static class RandevuDurumYardimcisi
{
    public static string Metin(RandevuDurum durum) => durum switch
    {
        RandevuDurum.Bekliyor => "Bekliyor",
        RandevuDurum.Onaylandi => "Onaylandı",
        RandevuDurum.Reddedildi => "Reddedildi",
        RandevuDurum.Tamamlandi => "Tamamlandı",
        RandevuDurum.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    public static string BadgeSinifi(RandevuDurum durum) => durum switch
    {
        RandevuDurum.Bekliyor => "bg-warning text-dark",
        RandevuDurum.Onaylandi => "bg-primary",
        RandevuDurum.Reddedildi => "bg-danger",
        RandevuDurum.Tamamlandi => "bg-success",
        RandevuDurum.IptalEdildi => "bg-secondary",
        _ => "bg-secondary"
    };
}

public class RandevuHayvanSecimViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
}

public class RandevuHizmetSecimViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class RandevuVeterinerSecimViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public string GorunenAd => string.IsNullOrWhiteSpace(Unvan) ? AdSoyad : $"{Unvan} {AdSoyad}";
}

public class UygunSaatOgesiViewModel
{
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string Baslangic { get; set; } = string.Empty;
    public string Bitis { get; set; } = string.Empty;
    public string Etiket => $"{Baslangic} - {Bitis}";
}

public class UygunSaatlerSonucuViewModel
{
    public bool Uygun { get; set; }
    public string? BilgiMesaji { get; set; }
    public int SureDakika { get; set; }
    public List<UygunSaatOgesiViewModel> Saatler { get; set; } = new();
}

public class RandevuOlusturViewModel
{
    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Display(Name = "Evcil Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih seçimi zorunludur.")]
    [DataType(DataType.Date)]
    [BugunVeyaGelecekTarih(ErrorMessage = "Geçmiş bir tarihe randevu alınamaz.")]
    [Display(Name = "Randevu Tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Saat seçimi zorunludur.")]
    [Display(Name = "Randevu Saati")]
    public string Saat { get; set; } = string.Empty;

    public List<RandevuHayvanSecimViewModel> Hayvanlar { get; set; } = new();
    public List<RandevuHizmetSecimViewModel> Hizmetler { get; set; } = new();
    public List<RandevuVeterinerSecimViewModel> Veterinerler { get; set; } = new();
    public List<UygunSaatOgesiViewModel> UygunSaatler { get; set; } = new();
}

public class RandevuListeItemViewModel
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAd { get; set; } = string.Empty;
    public string EvcilHayvanTur { get; set; } = string.Empty;
    public string HizmetAd { get; set; } = string.Empty;
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string? VeterinerUnvan { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
    public DateTime BaslangicZamani { get; set; }
    public DateTime BitisZamani { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public RandevuDurum Durum { get; set; }
    public string? RedNedeni { get; set; }
    public string? MuayeneNotu { get; set; }
}

public class RandevuDetayViewModel : RandevuListeItemViewModel
{
    public string? EvcilHayvanIrk { get; set; }
    public string? SahipEmail { get; set; }
    public DateTime OlusturmaZamani { get; set; }
}

public class RandevuReddetViewModel
{
    [Required]
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Red nedeni zorunludur.")]
    [StringLength(500, ErrorMessage = "Red nedeni en fazla 500 karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string RedNedeni { get; set; } = string.Empty;
}

public class RandevuMuayeneNotuViewModel
{
    [Required]
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Muayene notu zorunludur.")]
    [StringLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string MuayeneNotu { get; set; } = string.Empty;
}

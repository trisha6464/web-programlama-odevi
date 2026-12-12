using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class VeterinerListeItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Unvan { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }
    public string KlinikAdi { get; set; } = string.Empty;
    public List<string> Uzmanliklar { get; set; } = new();
    public List<string> Hizmetler { get; set; } = new();
    public int MusaitlikSayisi { get; set; }
}

public class SecimOgesiViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

public class VeterinerOlusturViewModel
{
    [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Ünvan en fazla 100 karakter olabilir.")]
    [Display(Name = "Ünvan")]
    public string? Unvan { get; set; }

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta (Giriş Hesabı)")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az {2}, en fazla {1} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Uzmanlıklar")]
    public List<int> SeciliUzmanlikIdleri { get; set; } = new();

    [Display(Name = "Verdiği Hizmetler")]
    public List<int> SeciliHizmetIdleri { get; set; } = new();

    public List<SecimOgesiViewModel> Klinikler { get; set; } = new();
    public List<SecimOgesiViewModel> TumUzmanliklar { get; set; } = new();
    public List<SecimOgesiViewModel> TumHizmetler { get; set; } = new();
}

public class VeterinerDuzenleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Ünvan en fazla 100 karakter olabilir.")]
    [Display(Name = "Ünvan")]
    public string? Unvan { get; set; }

    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Uzmanlıklar")]
    public List<int> SeciliUzmanlikIdleri { get; set; } = new();

    [Display(Name = "Verdiği Hizmetler")]
    public List<int> SeciliHizmetIdleri { get; set; } = new();

    public List<SecimOgesiViewModel> Klinikler { get; set; } = new();
    public List<SecimOgesiViewModel> TumUzmanliklar { get; set; } = new();
    public List<SecimOgesiViewModel> TumHizmetler { get; set; } = new();
}

public class MusaitlikSayfaViewModel
{
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string? VeterinerUnvan { get; set; }
    public List<MusaitlikItemViewModel> Saatler { get; set; } = new();
    public MusaitlikEkleViewModel YeniSaat { get; set; } = new();
}

public class MusaitlikItemViewModel
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}

public class MusaitlikEkleViewModel
{
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Gün seçimi zorunludur.")]
    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    [Display(Name = "Başlangıç Saati")]
    public TimeOnly Baslangic { get; set; } = new(9, 0);

    [Required(ErrorMessage = "Bitiş saati zorunludur.")]
    [Display(Name = "Bitiş Saati")]
    public TimeOnly Bitis { get; set; } = new(17, 0);
}

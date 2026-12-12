using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class KlinikDuzenleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Klinik adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Klinik Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string? Eposta { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public List<KlinikCalismaSaatiItemViewModel> CalismaSaatleri { get; set; } = new();
}

public class KlinikCalismaSaatiItemViewModel
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Açılış Saati")]
    public TimeOnly? Acilis { get; set; }

    [Display(Name = "Kapanış Saati")]
    public TimeOnly? Kapanis { get; set; }

    [Display(Name = "Kapalı")]
    public bool Kapali { get; set; }
}

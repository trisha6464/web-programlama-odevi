using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels.Admin;

public class UzmanlikFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Uzmanlık adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Uzmanlık adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Uzmanlık Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}

public class UzmanlikListeItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public int VeterinerSayisi { get; set; }
}

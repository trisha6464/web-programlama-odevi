using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class KlinikCalismaSaati
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    [Required(ErrorMessage = "Gün seçimi zorunludur.")]
    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Açılış Saati")]
    public TimeOnly? Acilis { get; set; }

    [Display(Name = "Kapanış Saati")]
    public TimeOnly? Kapanis { get; set; }

    [Display(Name = "Kapalı")]
    public bool Kapali { get; set; }
}

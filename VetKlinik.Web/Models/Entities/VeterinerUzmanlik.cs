namespace VetKlinik.Web.Models.Entities;

public class VeterinerUzmanlik
{
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int UzmanlikId { get; set; }
    public Uzmanlik? Uzmanlik { get; set; }
}

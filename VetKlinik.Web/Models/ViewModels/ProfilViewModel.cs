namespace VetKlinik.Web.Models.ViewModels;

public class ProfilViewModel
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public bool McpAnahtariVarMi { get; set; }
    public DateTime? McpAnahtarOlusturmaZamani { get; set; }
}

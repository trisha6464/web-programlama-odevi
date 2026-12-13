namespace VetKlinik.Web.Services;

public record ServisSonucu(bool Basarili, string? Mesaj = null, bool Bulunamadi = false)
{
    public static ServisSonucu Basari(string? mesaj = null) => new(true, mesaj);
    public static ServisSonucu Hata(string mesaj) => new(false, mesaj);
    public static ServisSonucu BulunamadiHatasi(string mesaj = "Kayıt bulunamadı.") => new(false, mesaj, true);
}

public record ServisSonucu<T>(bool Basarili, T? Veri, string? Mesaj = null, bool Bulunamadi = false)
{
    public static ServisSonucu<T> Basari(T veri, string? mesaj = null) => new(true, veri, mesaj);
    public static ServisSonucu<T> Hata(string mesaj) => new(false, default, mesaj);
    public static ServisSonucu<T> BulunamadiHatasi(string mesaj = "Kayıt bulunamadı.") => new(false, default, mesaj, true);
}

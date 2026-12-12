namespace VetKlinik.Web.Services;

public record ServisSonucu(bool Basarili, string? Mesaj = null)
{
    public static ServisSonucu Basari(string? mesaj = null) => new(true, mesaj);
    public static ServisSonucu Hata(string mesaj) => new(false, mesaj);
}

public record ServisSonucu<T>(bool Basarili, T? Veri, string? Mesaj = null)
{
    public static ServisSonucu<T> Basari(T veri, string? mesaj = null) => new(true, veri, mesaj);
    public static ServisSonucu<T> Hata(string mesaj) => new(false, default, mesaj);
}

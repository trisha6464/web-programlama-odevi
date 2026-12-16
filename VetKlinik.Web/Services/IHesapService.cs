using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services;

public interface IHesapService
{
    Task<IdentityResult> KayitOlAsync(RegisterViewModel model);
    Task<SignInResult> GirisYapAsync(LoginViewModel model);
    Task CikisYapAsync();

    Task<ProfilViewModel?> ProfilGetirAsync(string userId);
    Task<ServisSonucu<string>> McpAnahtariUretAsync(string userId);
    Task<ServisSonucu> McpAnahtariniIptalEtAsync(string userId);
    Task<ClaimsPrincipal?> McpAnahtariDogrulaAsync(string hamAnahtar, string schemeName);
}

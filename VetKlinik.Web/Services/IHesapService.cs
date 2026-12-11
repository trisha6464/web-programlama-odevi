using Microsoft.AspNetCore.Identity;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services;

public interface IHesapService
{
    Task<IdentityResult> KayitOlAsync(RegisterViewModel model);
    Task<SignInResult> GirisYapAsync(LoginViewModel model);
    Task CikisYapAsync();
}

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services;

public class HesapService : IHesapService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public HesapService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IdentityResult> KayitOlAsync(RegisterViewModel model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            AdSoyad = model.AdSoyad,
            Telefon = model.Telefon,
            PhoneNumber = model.Telefon,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            return createResult;
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roller.Uye);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return roleResult;
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return IdentityResult.Success;
    }

    public async Task<SignInResult> GirisYapAsync(LoginViewModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            return SignInResult.Failed;
        }

        return await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);
    }

    public async Task CikisYapAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<ProfilViewModel?> ProfilGetirAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        return new ProfilViewModel
        {
            AdSoyad = user.AdSoyad,
            Email = user.Email ?? string.Empty,
            Telefon = user.Telefon,
            McpAnahtariVarMi = !string.IsNullOrWhiteSpace(user.McpAnahtarHash),
            McpAnahtarOlusturmaZamani = user.McpAnahtarOlusturmaZamani
        };
    }

    public async Task<ServisSonucu<string>> McpAnahtariUretAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu<string>.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return ServisSonucu<string>.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        var rastgeleBytes = RandomNumberGenerator.GetBytes(32);
        var duzAnahtar = "vk_" + Convert.ToHexString(rastgeleBytes).ToLowerInvariant();
        var hash = AnahtarHashHesapla(duzAnahtar);

        user.McpAnahtarHash = hash;
        user.McpAnahtarOlusturmaZamani = DateTime.UtcNow;

        var sonuc = await _userManager.UpdateAsync(user);
        if (!sonuc.Succeeded)
        {
            var hata = string.Join(" ", sonuc.Errors.Select(e => e.Description));
            return ServisSonucu<string>.Hata(hata);
        }

        return ServisSonucu<string>.Basari(duzAnahtar, "Yeni MCP erişim anahtarınız oluşturuldu.");
    }

    public async Task<ServisSonucu> McpAnahtariniIptalEtAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ServisSonucu.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return ServisSonucu.BulunamadiHatasi("Kullanıcı bulunamadı.");
        }

        user.McpAnahtarHash = null;
        user.McpAnahtarOlusturmaZamani = null;

        var sonuc = await _userManager.UpdateAsync(user);
        if (!sonuc.Succeeded)
        {
            var hata = string.Join(" ", sonuc.Errors.Select(e => e.Description));
            return ServisSonucu.Hata(hata);
        }

        return ServisSonucu.Basari("MCP erişim anahtarınız iptal edildi.");
    }

    public async Task<ClaimsPrincipal?> McpAnahtariDogrulaAsync(string hamAnahtar, string schemeName)
    {
        if (string.IsNullOrWhiteSpace(hamAnahtar))
        {
            return null;
        }

        var hash = AnahtarHashHesapla(hamAnahtar.Trim());
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.McpAnahtarHash == hash);

        if (user is null || await _userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        var roller = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new("AdSoyad", user.AdSoyad)
        };

        foreach (var rol in roller)
        {
            claims.Add(new Claim(ClaimTypes.Role, rol));
        }

        var identity = new ClaimsIdentity(claims, schemeName);
        return new ClaimsPrincipal(identity);
    }

    private static string AnahtarHashHesapla(string duzAnahtar)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(duzAnahtar));
        return Convert.ToHexString(hashBytes);
    }
}

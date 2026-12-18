using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = $"{Roller.Uye},{Roller.Veteriner}")]
public class RandevuController : Controller
{
    private readonly IRandevuService _randevuService;

    public RandevuController(IRandevuService randevuService)
    {
        _randevuService = randevuService;
    }

    private string AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(RandevuDurum? durum = null)
    {
        if (User.IsInRole(Roller.Veteriner))
        {
            var vetRandevular = await _randevuService.VeterinerRandevulariniGetirAsync(AktifKullaniciId, durum);
            ViewBag.SeciliDurum = durum;
            return View("VeterinerIndex", vetRandevular);
        }

        var uyeRandevular = await _randevuService.UyeRandevulariniGetirAsync(AktifKullaniciId);
        return View(uyeRandevular);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (User.IsInRole(Roller.Veteriner))
        {
            var vetDetay = await _randevuService.VeterinerDetayGetirAsync(id, AktifKullaniciId);
            if (vetDetay is null)
            {
                return NotFound();
            }

            return View("VeterinerDetails", vetDetay);
        }

        var uyeDetay = await _randevuService.UyeDetayGetirAsync(id, AktifKullaniciId);
        if (uyeDetay is null)
        {
            return NotFound();
        }

        return View(uyeDetay);
    }

    [HttpGet]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Create()
    {
        var model = await _randevuService.OlusturFormuHazirlaAsync(AktifKullaniciId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Create(RandevuOlusturViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _randevuService.OlusturFormuHazirlaAsync(AktifKullaniciId, model);
            return View(model);
        }

        var sonuc = await _randevuService.OlusturAsync(AktifKullaniciId, model);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Randevu oluşturulamadı.");
            await _randevuService.OlusturFormuHazirlaAsync(AktifKullaniciId, model);
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = sonuc.Veri });
    }

    [HttpGet]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> UygunVeterinerler(int hizmetId)
    {
        var veterinerler = await _randevuService.HizmetIcinVeterinerleriGetirAsync(hizmetId);
        return Json(veterinerler);
    }

    [HttpGet]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> UygunSaatler(int hizmetId, DateTime tarih, int? veterinerId = null)
    {
        var sonuc = await _randevuService.UygunSaatleriGetirAsync(hizmetId, tarih, veterinerId);
        return Json(sonuc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> IptalEt(int id)
    {
        var sonuc = await _randevuService.IptalEtAsync(id, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Hata"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Veteriner)]
    public async Task<IActionResult> Onayla(int id)
    {
        var sonuc = await _randevuService.OnaylaAsync(id, AktifKullaniciId, adminMi: false);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Hata"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Veteriner)]
    public async Task<IActionResult> Reddet(RandevuReddetViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Red nedeni en fazla 500 karakter olmalı ve boş bırakılmamalıdır.";
            return RedirectToAction(nameof(Details), new { id = model.RandevuId });
        }

        var sonuc = await _randevuService.ReddetAsync(model.RandevuId, model.RedNedeni, AktifKullaniciId, adminMi: false);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Hata"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Details), new { id = model.RandevuId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Veteriner)]
    public async Task<IActionResult> MuayeneNotuEkle(RandevuMuayeneNotuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Muayene notu zorunludur ve en fazla 2000 karakter olabilir.";
            return RedirectToAction(nameof(Details), new { id = model.RandevuId });
        }

        var sonuc = await _randevuService.MuayeneNotuEkleAsync(model.RandevuId, model.MuayeneNotu, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Hata"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Details), new { id = model.RandevuId });
    }
}

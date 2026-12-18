using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Models.ViewModels.Admin;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class RandevuController : Controller
{
    private readonly IRandevuService _randevuService;

    public RandevuController(IRandevuService randevuService)
    {
        _randevuService = randevuService;
    }

    private string AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index(RandevuDurum? durum = null, int? veterinerId = null)
    {
        var model = await _randevuService.TumRandevulariGetirAsync(durum, veterinerId);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var detay = await _randevuService.AdminDetayGetirAsync(id);
        if (detay is null)
        {
            return NotFound();
        }

        return View(detay);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _randevuService.AdminFormIcinGetirAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminRandevuDuzenleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _randevuService.AdminFormSecenekleriniDoldurAsync(model);
            return View(model);
        }

        var sonuc = await _randevuService.AdminGuncelleAsync(model);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Randevu güncellenemedi.");
            await _randevuService.AdminFormSecenekleriniDoldurAsync(model);
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var sonuc = await _randevuService.OnaylaAsync(id, AktifKullaniciId, adminMi: true);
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
    public async Task<IActionResult> Reddet(RandevuReddetViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Red nedeni en fazla 500 karakter olmalı ve boş bırakılmamalıdır.";
            return RedirectToAction(nameof(Details), new { id = model.RandevuId });
        }

        var sonuc = await _randevuService.ReddetAsync(model.RandevuId, model.RedNedeni, AktifKullaniciId, adminMi: true);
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
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _randevuService.AdminSilAsync(id);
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

        return RedirectToAction(nameof(Index));
    }
}

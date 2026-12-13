using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class AsiKaydiController : Controller
{
    private readonly IAsiKaydiService _asiKaydiService;

    public AsiKaydiController(IAsiKaydiService asiKaydiService)
    {
        _asiKaydiService = asiKaydiService;
    }

    private string AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Create(int evcilHayvanId)
    {
        var model = await _asiKaydiService.YeniFormHazirlaAsync(evcilHayvanId, AktifKullaniciId);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AsiKaydiFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _asiKaydiService.OlusturAsync(model, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Aşı kaydı oluşturulamadı.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction("Details", "EvcilHayvan", new { id = model.EvcilHayvanId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _asiKaydiService.FormIcinGetirAsync(id, AktifKullaniciId);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AsiKaydiFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _asiKaydiService.GuncelleAsync(model, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Aşı kaydı güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction("Details", "EvcilHayvan", new { id = model.EvcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _asiKaydiService.SilAsync(id, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction("Details", "EvcilHayvan", new { id = sonuc.Veri });
        }

        TempData["Hata"] = sonuc.Mesaj;
        return RedirectToAction("Index", "EvcilHayvan");
    }
}

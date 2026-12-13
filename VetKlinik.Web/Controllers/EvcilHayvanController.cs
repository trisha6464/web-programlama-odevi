using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Uye)]
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanService _evcilHayvanService;

    public EvcilHayvanController(IEvcilHayvanService evcilHayvanService)
    {
        _evcilHayvanService = evcilHayvanService;
    }

    private string AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var liste = await _evcilHayvanService.SahibinHayvanlariniGetirAsync(AktifKullaniciId);
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var detay = await _evcilHayvanService.GetByIdForOwnerAsync(id, AktifKullaniciId);
        if (detay is null)
        {
            return NotFound();
        }

        return View(detay);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EvcilHayvanFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _evcilHayvanService.OlusturAsync(model, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Evcil hayvan kaydı oluşturulamadı.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = sonuc.Veri });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _evcilHayvanService.FormIcinGetirAsync(id, AktifKullaniciId);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _evcilHayvanService.GuncelleAsync(model, AktifKullaniciId);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Evcil hayvan bilgileri güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _evcilHayvanService.SilAsync(id, AktifKullaniciId);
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

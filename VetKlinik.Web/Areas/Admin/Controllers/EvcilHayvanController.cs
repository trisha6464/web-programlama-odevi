using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanService _evcilHayvanService;

    public EvcilHayvanController(IEvcilHayvanService evcilHayvanService)
    {
        _evcilHayvanService = evcilHayvanService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var liste = await _evcilHayvanService.TumunuGetirAsync();
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var detay = await _evcilHayvanService.AdminDetayGetirAsync(id);
        if (detay is null)
        {
            return NotFound();
        }

        return View(detay);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminEvcilHayvanFormViewModel
        {
            Sahipler = await _evcilHayvanService.SahipSecenekleriniGetirAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminEvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Sahipler = await _evcilHayvanService.SahipSecenekleriniGetirAsync();
            return View(model);
        }

        var sonuc = await _evcilHayvanService.AdminOlusturAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Evcil hayvan kaydı oluşturulamadı.");
            model.Sahipler = await _evcilHayvanService.SahipSecenekleriniGetirAsync();
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = sonuc.Veri });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _evcilHayvanService.AdminFormIcinGetirAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminEvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Sahipler = await _evcilHayvanService.SahipSecenekleriniGetirAsync();
            return View(model);
        }

        var sonuc = await _evcilHayvanService.AdminGuncelleAsync(model);
        if (sonuc.Bulunamadi)
        {
            return NotFound();
        }

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Evcil hayvan bilgileri güncellenemedi.");
            model.Sahipler = await _evcilHayvanService.SahipSecenekleriniGetirAsync();
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _evcilHayvanService.AdminSilAsync(id);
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

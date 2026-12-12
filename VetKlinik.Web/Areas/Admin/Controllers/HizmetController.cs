using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class HizmetController : Controller
{
    private readonly IHizmetService _hizmetService;

    public HizmetController(IHizmetService hizmetService)
    {
        _hizmetService = hizmetService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var liste = await _hizmetService.TumunuGetirAsync();
        return View(liste);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new HizmetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HizmetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _hizmetService.OlusturAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Hizmet oluşturulamadı.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _hizmetService.IdIleGetirAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(HizmetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _hizmetService.GuncelleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Hizmet güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _hizmetService.SilAsync(id);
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

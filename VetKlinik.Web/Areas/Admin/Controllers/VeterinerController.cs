using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class VeterinerController : Controller
{
    private readonly IVeterinerService _veterinerService;

    public VeterinerController(IVeterinerService veterinerService)
    {
        _veterinerService = veterinerService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var liste = await _veterinerService.TumunuGetirAsync();
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _veterinerService.OlusturModelHazirlaAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinerOlusturViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _veterinerService.OlusturSecenekleriniDoldurAsync(model);
            return View(model);
        }

        var sonuc = await _veterinerService.OlusturAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Veteriner oluşturulamadı.");
            await _veterinerService.OlusturSecenekleriniDoldurAsync(model);
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _veterinerService.DuzenleGetirAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VeterinerDuzenleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _veterinerService.DuzenleSecenekleriniDoldurAsync(model);
            return View(model);
        }

        var sonuc = await _veterinerService.GuncelleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj ?? "Veteriner güncellenemedi.");
            await _veterinerService.DuzenleSecenekleriniDoldurAsync(model);
            return View(model);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var sonuc = await _veterinerService.SilAsync(id);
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

    [HttpGet]
    public async Task<IActionResult> Musaitlik(int id)
    {
        var model = await _veterinerService.MusaitlikSayfasiGetirAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle([Bind(Prefix = "YeniSaat")] MusaitlikEkleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var sayfaModel = await _veterinerService.MusaitlikSayfasiGetirAsync(model.VeterinerId);
            if (sayfaModel is null)
            {
                return NotFound();
            }

            sayfaModel.YeniSaat = model;
            return View(nameof(Musaitlik), sayfaModel);
        }

        var sonuc = await _veterinerService.MusaitlikEkleAsync(model);
        if (!sonuc.Basarili)
        {
            TempData["Hata"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Basari"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Musaitlik), new { id = model.VeterinerId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int id, int veterinerId)
    {
        var sonuc = await _veterinerService.MusaitlikSilAsync(id, veterinerId);
        if (sonuc.Basarili)
        {
            TempData["Basari"] = sonuc.Mesaj;
        }
        else
        {
            TempData["Hata"] = sonuc.Mesaj;
        }

        return RedirectToAction(nameof(Musaitlik), new { id = veterinerId });
    }
}

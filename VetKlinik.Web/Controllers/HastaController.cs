using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Veteriner)]
public class HastaController : Controller
{
    private readonly IEvcilHayvanService _evcilHayvanService;
    private readonly IAsiKaydiService _asiKaydiService;

    public HastaController(
        IEvcilHayvanService evcilHayvanService,
        IAsiKaydiService asiKaydiService)
    {
        _evcilHayvanService = evcilHayvanService;
        _asiKaydiService = asiKaydiService;
    }

    private string AktifKullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var liste = await _evcilHayvanService.VeterinerHastalariniGetirAsync(AktifKullaniciId);
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var detay = await _evcilHayvanService.VeterinerHastaDetayGetirAsync(id, AktifKullaniciId);
        if (detay is null)
        {
            return NotFound();
        }

        return View(detay);
    }

    [HttpGet]
    public async Task<IActionResult> AsiEkle(int evcilHayvanId)
    {
        var model = await _asiKaydiService.VeterinerYeniFormHazirlaAsync(evcilHayvanId, AktifKullaniciId);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiEkle(AsiKaydiFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var sonuc = await _asiKaydiService.VeterinerOlusturAsync(model, AktifKullaniciId);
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
        return RedirectToAction(nameof(Details), new { id = model.EvcilHayvanId });
    }
}

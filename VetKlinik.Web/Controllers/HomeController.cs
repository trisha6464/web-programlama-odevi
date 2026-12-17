using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHizmetService _hizmetService;
    private readonly IVeterinerService _veterinerService;

    public HomeController(IHizmetService hizmetService, IVeterinerService veterinerService)
    {
        _hizmetService = hizmetService;
        _veterinerService = veterinerService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Hizmetler()
    {
        ViewBag.Veterinerler = await _veterinerService.ApiTumunuGetirAsync();
        var hizmetler = await _hizmetService.ApiAktifHizmetleriGetirAsync();
        return View(hizmetler);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HataKodu(int kod)
    {
        Response.StatusCode = kod;

        return kod switch
        {
            StatusCodes.Status404NotFound => View("NotFound"),
            StatusCodes.Status403Forbidden => View("Forbidden"),
            _ => View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
        };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

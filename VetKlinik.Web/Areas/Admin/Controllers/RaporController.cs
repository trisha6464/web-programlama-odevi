using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = Roller.Admin)]
public class RaporController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}

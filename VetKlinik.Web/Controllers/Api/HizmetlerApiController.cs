using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/hizmetler")]
[AllowAnonymous]
public class HizmetlerApiController : ControllerBase
{
    private readonly IHizmetService _hizmetService;

    public HizmetlerApiController(IHizmetService hizmetService)
    {
        _hizmetService = hizmetService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<HizmetDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HizmetDto>>> Getir()
    {
        var hizmetler = await _hizmetService.ApiAktifHizmetleriGetirAsync();
        return Ok(hizmetler);
    }
}

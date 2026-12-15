using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
[AllowAnonymous]
public class VeterinerlerApiController : ControllerBase
{
    private readonly IVeterinerService _veterinerService;

    public VeterinerlerApiController(IVeterinerService veterinerService)
    {
        _veterinerService = veterinerService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<VeterinerOzetDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VeterinerOzetDto>>> Getir([FromQuery] string? uzmanlik = null)
    {
        var liste = await _veterinerService.ApiTumunuGetirAsync(uzmanlik);
        return Ok(liste);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VeterinerDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeterinerDetayDto>> DetayGetir(int id)
    {
        var detay = await _veterinerService.ApiDetayGetirAsync(id);
        if (detay is null)
        {
            return NotFound(new { mesaj = "Veteriner bulunamadı." });
        }

        return Ok(detay);
    }
}

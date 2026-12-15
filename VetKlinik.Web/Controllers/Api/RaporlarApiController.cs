using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = Roller.Admin)]
public class RaporlarApiController : ControllerBase
{
    private readonly IRaporService _raporService;

    public RaporlarApiController(IRaporService raporService)
    {
        _raporService = raporService;
    }

    [HttpGet("hizmet-ciro")]
    [ProducesResponseType(typeof(HizmetCiroRaporuYanitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<HizmetCiroRaporuYanitDto>> HizmetCiro(
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null)
    {
        var sonuc = await _raporService.HizmetCiroRaporuGetirAsync(baslangic, bitis);
        if (!sonuc.Basarili)
        {
            return BadRequest(new { mesaj = sonuc.Mesaj });
        }

        return Ok(sonuc.Veri);
    }
}

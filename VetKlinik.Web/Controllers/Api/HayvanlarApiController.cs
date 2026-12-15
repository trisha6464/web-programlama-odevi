using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/hayvanlar")]
[Authorize(Roles = $"{Roller.Uye},{Roller.Admin}")]
public class HayvanlarApiController : ControllerBase
{
    private readonly IEvcilHayvanService _evcilHayvanService;

    public HayvanlarApiController(IEvcilHayvanService evcilHayvanService)
    {
        _evcilHayvanService = evcilHayvanService;
    }

    [HttpGet("{id:int}/asi-gecmisi")]
    [ProducesResponseType(typeof(HayvanAsiGecmisiYanitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HayvanAsiGecmisiYanitDto>> AsiGecmisi(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var adminMi = User.IsInRole(Roller.Admin);

        var sonuc = await _evcilHayvanService.ApiAsiGecmisiGetirAsync(id, userId, adminMi);
        if (sonuc.Bulunamadi)
        {
            return NotFound(new { mesaj = sonuc.Mesaj });
        }

        if (sonuc.Yetkisiz)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mesaj = sonuc.Mesaj });
        }

        return Ok(sonuc.Veri);
    }
}

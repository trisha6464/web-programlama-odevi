using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Dtos;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Services;

namespace VetKlinik.Web.Controllers.Api;

[ApiController]
[Route("api/randevular")]
public class RandevularApiController : ControllerBase
{
    private readonly IRandevuService _randevuService;

    public RandevularApiController(IRandevuService randevuService)
    {
        _randevuService = randevuService;
    }

    [HttpGet("uygun-saatler")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UygunSaatlerYanitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UygunSaatlerYanitDto>> UygunSaatler(
        [FromQuery] int hizmetId,
        [FromQuery] DateTime? tarih,
        [FromQuery] int? veterinerId = null)
    {
        if (!tarih.HasValue)
        {
            return BadRequest(new { mesaj = "Tarih parametresi zorunludur." });
        }

        var sonuc = await _randevuService.ApiUygunSaatleriGetirAsync(hizmetId, tarih.Value, veterinerId);
        if (sonuc.Bulunamadi)
        {
            return NotFound(new { mesaj = sonuc.Mesaj });
        }

        if (!sonuc.Basarili)
        {
            return BadRequest(new { mesaj = sonuc.Mesaj });
        }

        return Ok(sonuc.Veri);
    }

    [HttpPost]
    [Authorize(Roles = Roller.Uye)]
    [ProducesResponseType(typeof(RandevuOlusturYanitDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RandevuOlusturYanitDto>> Olustur([FromBody] RandevuOlusturIstekDto istek)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var sonuc = await _randevuService.ApiOlusturAsync(userId, istek);

        if (sonuc.Yetkisiz)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mesaj = sonuc.Mesaj });
        }

        if (sonuc.Bulunamadi)
        {
            return NotFound(new { mesaj = sonuc.Mesaj });
        }

        if (sonuc.Cakisma)
        {
            return Conflict(new { mesaj = sonuc.Mesaj });
        }

        if (!sonuc.Basarili)
        {
            return BadRequest(new { mesaj = sonuc.Mesaj });
        }

        return Created($"/api/randevular/{sonuc.Veri!.Id}", sonuc.Veri);
    }
}

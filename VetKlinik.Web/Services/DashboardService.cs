using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels.Admin;

namespace VetKlinik.Web.Services;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetirAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<AdminDashboardViewModel> GetirAsync()
    {
        var uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);

        return new AdminDashboardViewModel
        {
            ToplamHizmet = await _context.Hizmetler.CountAsync(),
            ToplamVeteriner = await _context.Veterinerler.CountAsync(),
            ToplamUye = uyeler.Count,
            BekleyenRandevu = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurum.Bekliyor)
        };
    }
}

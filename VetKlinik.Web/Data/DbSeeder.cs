using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Data;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();
        await SeedDomainAsync(context);
        await SeedIdentityAsync(context, roleManager, userManager, configuration);
    }

    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedDomainAsync(context);
    }

    private static async Task SeedDomainAsync(AppDbContext context)
    {
        if (!await context.Klinikler.AnyAsync())
        {
            var klinik = new Klinik
            {
                Ad = "Patika Veteriner Kliniği",
                Adres = "Atatürk Bulvarı No: 42, Merkez / Sakarya",
                Telefon = "0264 555 01 02",
                Eposta = "iletisim@patikavetklinik.com",
                Aciklama = "Evcil dostlarınız için modern tanı, tedavi ve koruyucu hekimlik hizmetleri.",
                CalismaSaatleri = new List<KlinikCalismaSaati>
                {
                    new() { Gun = DayOfWeek.Monday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Tuesday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Wednesday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Thursday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Friday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Saturday, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0), Kapali = false },
                    new() { Gun = DayOfWeek.Sunday, Acilis = null, Kapanis = null, Kapali = true }
                }
            };

            context.Klinikler.Add(klinik);
        }

        if (!await context.Hizmetler.AnyAsync())
        {
            var hizmetler = new List<Hizmet>
            {
                new()
                {
                    Ad = "Muayene",
                    SureDakika = 30,
                    Ucret = 600m,
                    Aciklama = "Kapsamlı genel sağlık ve fiziksel muayene",
                    Aktif = true
                },
                new()
                {
                    Ad = "Aşı",
                    SureDakika = 20,
                    Ucret = 450m,
                    Aciklama = "Rutin ve koruyucu aşı uygulamaları",
                    Aktif = true
                },
                new()
                {
                    Ad = "Kısırlaştırma",
                    SureDakika = 90,
                    Ucret = 3500m,
                    Aciklama = "Cerrahi kısırlaştırma operasyonu ve operasyon sonrası kontrol",
                    Aktif = true
                },
                new()
                {
                    Ad = "Diş Temizliği",
                    SureDakika = 45,
                    Ucret = 1500m,
                    Aciklama = "Ultrasonik diş taşı temizliği ve ağız sağlığı bakımı",
                    Aktif = true
                },
                new()
                {
                    Ad = "Tıraş ve Bakım",
                    SureDakika = 60,
                    Ucret = 800m,
                    Aciklama = "Tüy kesimi, hijyenik banyo, tırnak kesimi ve kulak bakımı",
                    Aktif = true
                },
                new()
                {
                    Ad = "Check-Up",
                    SureDakika = 45,
                    Ucret = 1200m,
                    Aciklama = "Genel kontrol, kan tahlili ve koruyucu sağlık taraması",
                    Aktif = true
                }
            };

            context.Hizmetler.AddRange(hizmetler);
        }

        if (!await context.Uzmanliklar.AnyAsync())
        {
            var uzmanliklar = new List<Uzmanlik>
            {
                new()
                {
                    Ad = "İç Hastalıkları",
                    Aciklama = "Dahili hastalıkların tanı, tedavi ve takibi"
                },
                new()
                {
                    Ad = "Cerrahi",
                    Aciklama = "Yumuşak doku ve ortopedik cerrahi müdahaleler"
                },
                new()
                {
                    Ad = "Ağız ve Diş Sağlığı",
                    Aciklama = "Dental muayene, diş temizliği ve ağız içi tedaviler"
                },
                new()
                {
                    Ad = "Dermatoloji ve Bakım",
                    Aciklama = "Deri hastalıkları, alerji ve medikal bakım uygulamaları"
                },
                new()
                {
                    Ad = "Koruyucu Hekimlik",
                    Aciklama = "Aşılama programları, parazit kontrolü ve periyodik check-up"
                }
            };

            context.Uzmanliklar.AddRange(uzmanliklar);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedIdentityAsync(
        AppDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        foreach (var rol in Roller.TumRoller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        const string adminEmail = "B241210055@ogr.sakarya.edu.tr";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                AdSoyad = "Sistem Yöneticisi",
                EmailConfirmed = true
            };

            var adminSifre = configuration["Seed:AdminSifre"] ?? "sau";
            var createResult = await userManager.CreateAsync(adminUser, adminSifre);
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roller.Admin);
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, Roller.Admin))
        {
            await userManager.AddToRoleAsync(adminUser, Roller.Admin);
        }

        var klinik = await context.Klinikler.FirstOrDefaultAsync();
        if (klinik is null)
        {
            return;
        }

        var demoVeterinerSifre = configuration["Seed:DemoVeterinerSifre"] ?? "vet123";
        var demoVeterinerler = new[]
        {
            (Email: "ahmet.yilmaz@patikavetklinik.com", AdSoyad: "Ahmet Yılmaz", Unvan: "Uzm. Vet. Hek.", Telefon: "0532 100 00 01"),
            (Email: "zeynep.kaya@patikavetklinik.com", AdSoyad: "Zeynep Kaya", Unvan: "Vet. Hek.", Telefon: "0532 100 00 02")
        };

        foreach (var demoVet in demoVeterinerler)
        {
            var vetUser = await userManager.FindByEmailAsync(demoVet.Email);
            if (vetUser is null)
            {
                vetUser = new ApplicationUser
                {
                    UserName = demoVet.Email,
                    Email = demoVet.Email,
                    AdSoyad = demoVet.AdSoyad,
                    Telefon = demoVet.Telefon,
                    PhoneNumber = demoVet.Telefon,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(vetUser, demoVeterinerSifre);
                if (!createResult.Succeeded)
                {
                    continue;
                }
            }

            if (!await userManager.IsInRoleAsync(vetUser, Roller.Veteriner))
            {
                await userManager.AddToRoleAsync(vetUser, Roller.Veteriner);
            }

            var veterinerKaydiVarMi = await context.Veterinerler
                .AnyAsync(v => v.ApplicationUserId == vetUser.Id);

            if (!veterinerKaydiVarMi)
            {
                context.Veterinerler.Add(new Veteriner
                {
                    KlinikId = klinik.Id,
                    ApplicationUserId = vetUser.Id,
                    AdSoyad = demoVet.AdSoyad,
                    Unvan = demoVet.Unvan
                });
            }
        }

        await context.SaveChangesAsync();
    }
}

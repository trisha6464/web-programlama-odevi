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

        await SeedVeterinerDetaylariAsync(context);
        var uyeKullanicilar = await SeedDemoUyelerAsync(userManager, configuration);
        await SeedHayvanlarVeAsilarAsync(context, uyeKullanicilar);
        await SeedRandevularAsync(context);
    }

    private static async Task SeedVeterinerDetaylariAsync(AppDbContext context)
    {
        var veterinerler = await context.Veterinerler
            .Include(v => v.VeterinerUzmanliklar)
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.MusaitlikSaatleri)
            .OrderBy(v => v.Id)
            .ToListAsync();

        if (veterinerler.Count == 0)
        {
            return;
        }

        var tumUzmanliklar = await context.Uzmanliklar.OrderBy(u => u.Id).ToListAsync();
        var tumHizmetler = await context.Hizmetler.OrderBy(h => h.Id).ToListAsync();
        var calismaGunleri = new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday
        };

        for (var i = 0; i < veterinerler.Count; i++)
        {
            var vet = veterinerler[i];

            if (vet.VeterinerUzmanliklar.Count == 0 && tumUzmanliklar.Count > 0)
            {
                var atanacakUzmanliklar = i == 0
                    ? tumUzmanliklar.Where(u => u.Ad is "İç Hastalıkları" or "Cerrahi" or "Koruyucu Hekimlik").ToList()
                    : tumUzmanliklar.Where(u => u.Ad is "Ağız ve Diş Sağlığı" or "Dermatoloji ve Bakım" or "Koruyucu Hekimlik").ToList();

                if (atanacakUzmanliklar.Count == 0)
                {
                    atanacakUzmanliklar = tumUzmanliklar.Take(2).ToList();
                }

                foreach (var u in atanacakUzmanliklar)
                {
                    vet.VeterinerUzmanliklar.Add(new VeterinerUzmanlik { VeterinerId = vet.Id, UzmanlikId = u.Id });
                }
            }

            if (vet.VeterinerHizmetler.Count == 0 && tumHizmetler.Count > 0)
            {
                foreach (var h in tumHizmetler)
                {
                    vet.VeterinerHizmetler.Add(new VeterinerHizmet { VeterinerId = vet.Id, HizmetId = h.Id });
                }
            }

            if (vet.MusaitlikSaatleri.Count == 0)
            {
                foreach (var gun in calismaGunleri)
                {
                    vet.MusaitlikSaatleri.Add(new MusaitlikSaati
                    {
                        VeterinerId = vet.Id,
                        Gun = gun,
                        Baslangic = new TimeOnly(9, 0),
                        Bitis = new TimeOnly(17, 0)
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task<List<ApplicationUser>> SeedDemoUyelerAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        var demoUyeSifre = configuration["Seed:DemoUyeSifre"] ?? "uye123";
        var demoUyeler = new[]
        {
            (Email: "ayse.demir@vetklinik.local", AdSoyad: "Ayşe Demir", Telefon: "0533 210 11 01"),
            (Email: "mehmet.can@vetklinik.local", AdSoyad: "Mehmet Can", Telefon: "0534 210 11 02"),
            (Email: "elif.sahin@vetklinik.local", AdSoyad: "Elif Şahin", Telefon: "0535 210 11 03")
        };

        var olusanUyeler = new List<ApplicationUser>();

        foreach (var demo in demoUyeler)
        {
            var uye = await userManager.FindByEmailAsync(demo.Email);
            if (uye is null)
            {
                uye = new ApplicationUser
                {
                    UserName = demo.Email,
                    Email = demo.Email,
                    AdSoyad = demo.AdSoyad,
                    Telefon = demo.Telefon,
                    PhoneNumber = demo.Telefon,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(uye, demoUyeSifre);
                if (!result.Succeeded)
                {
                    continue;
                }
            }

            if (!await userManager.IsInRoleAsync(uye, Roller.Uye))
            {
                await userManager.AddToRoleAsync(uye, Roller.Uye);
            }

            olusanUyeler.Add(uye);
        }

        return olusanUyeler;
    }

    private static async Task SeedHayvanlarVeAsilarAsync(AppDbContext context, List<ApplicationUser> uyeler)
    {
        if (uyeler.Count < 3 || await context.EvcilHayvanlar.AnyAsync())
        {
            return;
        }

        var bugun = DateTime.Today;

        var pamuk = new EvcilHayvan
        {
            SahipId = uyeler[0].Id,
            Ad = "Pamuk",
            Tur = "Kedi",
            Irk = "Van Kedisi",
            DogumTarihi = bugun.AddYears(-3),
            Kilo = 4.2,
            AsiKayitlari = new List<AsiKaydi>
            {
                new() { AsiAdi = "Kuduz Aşısı", YapildigiTarih = bugun.AddMonths(-11).AddDays(-20), SonrakiDozTarihi = bugun.AddDays(10) },
                new() { AsiAdi = "Karma Aşı", YapildigiTarih = bugun.AddMonths(-6), SonrakiDozTarihi = bugun.AddMonths(6) }
            }
        };

        var karabas = new EvcilHayvan
        {
            SahipId = uyeler[0].Id,
            Ad = "Karabaş",
            Tur = "Köpek",
            Irk = "Golden Retriever",
            DogumTarihi = bugun.AddYears(-4),
            Kilo = 28.5,
            AsiKayitlari = new List<AsiKaydi>
            {
                new() { AsiAdi = "Kuduz Aşısı", YapildigiTarih = bugun.AddYears(-1).AddDays(-15), SonrakiDozTarihi = bugun.AddDays(-15) },
                new() { AsiAdi = "İç-Dış Parazit", YapildigiTarih = bugun.AddMonths(-2), SonrakiDozTarihi = bugun.AddDays(25) }
            }
        };

        var mirnav = new EvcilHayvan
        {
            SahipId = uyeler[1].Id,
            Ad = "Mırnav",
            Tur = "Kedi",
            Irk = "Tekir",
            DogumTarihi = bugun.AddYears(-2),
            Kilo = 3.8,
            AsiKayitlari = new List<AsiKaydi>
            {
                new() { AsiAdi = "Lösemi Aşısı", YapildigiTarih = bugun.AddMonths(-11), SonrakiDozTarihi = bugun.AddDays(18) }
            }
        };

        var boncuk = new EvcilHayvan
        {
            SahipId = uyeler[1].Id,
            Ad = "Boncuk",
            Tur = "Kuş",
            Irk = "Muhabbet Kuşu",
            DogumTarihi = bugun.AddYears(-1),
            Kilo = 0.04,
            AsiKayitlari = new List<AsiKaydi>
            {
                new() { AsiAdi = "Vitamin ve Genel Koruma", YapildigiTarih = bugun.AddMonths(-3), SonrakiDozTarihi = bugun.AddMonths(3) }
            }
        };

        var pasa = new EvcilHayvan
        {
            SahipId = uyeler[2].Id,
            Ad = "Paşa",
            Tur = "Köpek",
            Irk = "Beagle",
            DogumTarihi = bugun.AddYears(-5),
            Kilo = 13.4,
            AsiKayitlari = new List<AsiKaydi>
            {
                new() { AsiAdi = "Karma Aşı (DHPPi-L)", YapildigiTarih = bugun.AddYears(-1).AddDays(-5), SonrakiDozTarihi = bugun.AddDays(-5) },
                new() { AsiAdi = "Kuduz Aşısı", YapildigiTarih = bugun.AddMonths(-4), SonrakiDozTarihi = bugun.AddMonths(8) }
            }
        };

        context.EvcilHayvanlar.AddRange(pamuk, karabas, mirnav, boncuk, pasa);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRandevularAsync(AppDbContext context)
    {
        if (await context.Randevular.AnyAsync())
        {
            return;
        }

        var hayvanlar = await context.EvcilHayvanlar.OrderBy(e => e.Id).ToListAsync();
        var veterinerler = await context.Veterinerler.OrderBy(v => v.Id).ToListAsync();
        var hizmetler = await context.Hizmetler.OrderBy(h => h.Id).ToListAsync();

        if (hayvanlar.Count < 5 || veterinerler.Count < 2 || hizmetler.Count < 4)
        {
            return;
        }

        Hizmet HizmetBul(string ad) => hizmetler.FirstOrDefault(h => h.Ad == ad) ?? hizmetler[0];

        var bugun = DateTime.Today;
        var muayene = HizmetBul("Muayene");
        var asi = HizmetBul("Aşı");
        var dis = HizmetBul("Diş Temizliği");
        var tiras = HizmetBul("Tıraş ve Bakım");
        var checkUp = HizmetBul("Check-Up");

        DateTime PazartesiVeyaIsGunu(int gunFarki, int saat, int dakika)
        {
            var tarih = bugun.AddDays(gunFarki);
            if (tarih.DayOfWeek == DayOfWeek.Sunday)
            {
                tarih = tarih.AddDays(gunFarki < 0 ? -1 : 1);
            }
            return tarih.AddHours(saat).AddMinutes(dakika);
        }

        Randevu RandevuOlustur(
            EvcilHayvan hayvan,
            Hizmet hizmet,
            Veteriner vet,
            DateTime baslangic,
            RandevuDurum durum,
            string? muayeneNotu = null) => new()
            {
                EvcilHayvanId = hayvan.Id,
                HizmetId = hizmet.Id,
                VeterinerId = vet.Id,
                BaslangicZamani = baslangic,
                BitisZamani = baslangic.AddMinutes(hizmet.SureDakika),
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = durum,
                MuayeneNotu = muayeneNotu,
                OlusturmaZamani = baslangic.AddDays(-2).ToUniversalTime()
            };

        var randevular = new List<Randevu>
        {
            RandevuOlustur(hayvanlar[0], muayene, veterinerler[0], PazartesiVeyaIsGunu(-21, 10, 0), RandevuDurum.Tamamlandi, "Genel sağlık durumu iyi, ateş normal."),
            RandevuOlustur(hayvanlar[1], asi, veterinerler[0], PazartesiVeyaIsGunu(-16, 11, 0), RandevuDurum.Tamamlandi, "Rutin aşılama sorunsuz uygulandı."),
            RandevuOlustur(hayvanlar[2], dis, veterinerler[1], PazartesiVeyaIsGunu(-12, 14, 0), RandevuDurum.Tamamlandi, "Diş taşı temizliği tamamlandı, ağız hijyeni iyi."),
            RandevuOlustur(hayvanlar[3], muayene, veterinerler[1], PazartesiVeyaIsGunu(-8, 15, 0), RandevuDurum.Tamamlandi, "Tüy ve solunum muayenesi normal."),
            RandevuOlustur(hayvanlar[4], checkUp, veterinerler[0], PazartesiVeyaIsGunu(-5, 9, 30), RandevuDurum.Tamamlandi, "Kan değerleri referans aralığında."),
            RandevuOlustur(hayvanlar[1], tiras, veterinerler[1], PazartesiVeyaIsGunu(-3, 13, 0), RandevuDurum.Tamamlandi, "Tüy bakımı ve tırnak kesimi yapıldı."),
            RandevuOlustur(hayvanlar[0], asi, veterinerler[0], PazartesiVeyaIsGunu(2, 10, 0), RandevuDurum.Onaylandi),
            RandevuOlustur(hayvanlar[4], muayene, veterinerler[1], PazartesiVeyaIsGunu(4, 14, 0), RandevuDurum.Bekliyor)
        };

        context.Randevular.AddRange(randevular);
        await context.SaveChangesAsync();
    }
}

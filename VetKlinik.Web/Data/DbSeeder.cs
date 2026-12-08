using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Models.Entities;

namespace VetKlinik.Web.Data;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();
        await SeedAsync(context);
    }

    public static async Task SeedAsync(AppDbContext context)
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
}

# AGENTS.md

## Proje Özeti

Bu proje, ASP.NET Core MVC (.NET 10) kullanılarak geliştirilen bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir (Üniversite Web Programlama Dersi Projesi).

- **Teknoloji Yığını:** ASP.NET Core MVC (.NET 10), C#, SQLite, Entity Framework Core (Code First + Migration) + LINQ, ASP.NET Core Identity, `ModelContextProtocol.AspNetCore`, Bootstrap 5, jQuery ve `jquery-validation`.
- **Temel Varlıklar (Tam CRUD):** Klinik, Hizmet, Veteriner, Evcil Hayvan, Aşı Kaydı, Randevu.
- **Roller:** `Admin`, `Veteriner`, `Üye`.
- **Mimari:** MVC arayüzü, REST API ve MCP sunucusu aynı `Services` katmanını kullanır. Randevular `Bekliyor` durumunda oluşturulur, `Admin` veya ilgili `Veteriner` tarafından onaylanır/reddedilir; çakışma kontrolü hizmet süresini dikkate alır.

## Geliştirme Kuralları

1. **Dil ve Adlandırma:** Arayüz dili Türkçedir. Kod tanımlayıcıları (sınıf, metot, özellik adları) Türkçe alan terimlerini kullanır ancak Türkçe karakter içermez (`Klinik`, `Hizmet`, `Veteriner`, `EvcilHayvan`, `AsiKaydi`, `Randevu`).
2. **Katman Sorumluluğu:** İş kuralları **YALNIZCA** `Services` katmanında yazılır. MVC controller'lar, API controller'lar ve MCP araçları iş mantığı içermez, sadece servisleri çağırır.
3. **REST API Kuralları:** REST API asla entity döndürmez, yalnızca DTO döndürür; LINQ ile filtreleme yapar ve `200`, `201`, `400`, `401`, `403`, `404`, `409` HTTP durum kodlarını doğru kullanır.
4. **Sahiplik ve Yetki Kontrolü:** Sahiplik/yetki kontrolü servis katmanında kullanıcı ID'si ile yapılır. Bir üye başka bir üyenin verisini URL'de ID değiştirerek dahi göremez; başkasının kaydı istenirse `404` veya `403` döner.
5. **Doğrulama (Validation):** Her form için hem sunucu tarafında (`DataAnnotations`) hem de istemci tarafında (`jquery-validation` / `jquery-validation-unobtrusive`) doğrulama çalışmalıdır.
6. **Derleme Kontrolü:** Her değişiklikten sonra `dotnet build` çalıştırılmalı ve oluşan hatalar düzeltilmelidir.
7. **Git Kısıtlaması:** **ASLA** `git commit`, `git push` veya `git init` komutu çalıştırılmaz.
8. **Gizli Bilgiler ve Seed Verisi:** Şifre, token veya gizli anahtarlar koda gömülmez; yalnızca ödevde belirtilen yönetici (Admin) hesabı seed edilir.

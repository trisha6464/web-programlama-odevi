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

## Proje Durumu

### Tamamlanan Aşamalar (Commit 1–10)
- **Commit 1:** Proje iskeleti, klasör yapısı, Bootstrap 5 layout, `AGENTS.md` ve `README.md` başlığı.
- **Commit 2:** EF Core veri modeli (SQLite, Code First): `Klinik`, `KlinikCalismaSaati`, `Hizmet`, `Uzmanlik`, `Veteriner`, `VeterinerUzmanlik`, `VeterinerHizmet`, `MusaitlikSaati`, `EvcilHayvan`, `AsiKaydi`, `Randevu` (`RandevuDurum` enum), `ApplicationUser`; seed ve otomatik migration.
- **Commit 3:** ASP.NET Core Identity entegrasyonu (`Admin`, `Veteriner`, `Uye` rolleri), `Register`/`Login`/`Logout`/`AccessDenied`, Admin seed hesabı ve rol bazlı navbar.
- **Commit 4:** Admin paneli (`Areas/Admin`): Klinik ve çalışma saatleri, Hizmet, Veteriner (Identity kullanıcısı + uzmanlık + hizmet + müsaitlik) ve Uzmanlık CRUD ile Admin dashboard.
- **Commit 5:** Üye ve Admin için Evcil Hayvan (`EvcilHayvan`) ve Aşı Kaydı (`AsiKaydi`) CRUD işlemleri; JPG/PNG (maks. 2 MB) uzantı + içerik (magic-bytes) kontrollü ve GUID adlandırmalı fotoğraf yükleme/temizleme (`wwwroot/uploads/pets`); servis katmanında sahiplik doğrulaması (başkasının kaydında `404`); hayvan detayında yaklaşan (30 gün içi) ve süresi geçmiş aşı dozlarının Bootstrap badge ile vurgulanması.
- **Commit 6:** Randevu sistemi (`RandevuService` / `IRandevuService`): geçmiş tarih engeli, klinik çalışma saati, veteriner hizmet/müsaitlik aralığı ve hizmet süresine göre çakışma kontrolü (`yeni.baslangic < mevcut.bitis && yeni.bitis > mevcut.baslangic`); üye jQuery AJAX destekli randevu alma ve iptal; veteriner randevu onay/ret, muayene notu ile tamamlama ve randevulu hastaların aşı kayıtlarını görüntüleme/ekleme (`HastaController`); Admin tüm randevular için filtreleme, onay/ret, düzenleme ve silme.
- **Commit 7:** REST API controller'ları (`Controllers/Api`), `Dtos/` altında DTO projeksiyonları (`Select` / `GroupBy`), `RaporService` ile hizmet bazlı ciro raporu, `200`/`201`/`400`/`401`/`403`/`404`/`409` durum kodları, OpenAPI + Scalar (`/scalar/v1`), Admin `Raporlar` ekranı (`fetch`) ve `api-ornekleri.http`.
- **Commit 8:** MCP sunucusu (`ModelContextProtocol.AspNetCore`, stateless HTTP transport `/mcp`), `Mcp/VetMcpTools` (`uygun_saatler`, `asi_takvimi`, `randevu_olustur`, `randevularim`), profil sayfasında tek seferlik MCP erişim anahtarı üretimi (SHA-256 hash `ApplicationUser.McpAnahtarHash` alanında saklanır) ve `McpBearerAuthenticationHandler` ile `Authorization: Bearer` doğrulaması.
- **Commit 9:** Doğrulama (istemci/sunucu özel tarih öznitelikleri, `tr-TR` kültürü ve `TrOndalikModelBinder` + jQuery validation virgül/nokta uyumu), AntiForgery/yetki/sahiplik güvenlik denetimi, özel `404`/`403`/genel hata sayfaları, merkezi `TempData` bildirimleri (`_BildirimMesajlari`), genel `Hizmetler` sayfası, mobil uyumlu Bootstrap cila ve demo veri tohumlama (3 üye, 5 hayvan, aşı kayıtları, 6 geçmiş tamamlanmış + 2 yaklaşan randevu).
- **Commit 10:** `README.md` dokümantasyonu (proje tanıtımı, kurulum, demo hesaplar ve rol matrisi, Mermaid ER diyagramı, REST API örnekleri, MCP araçları ve ekran görüntüsü yer tutucuları).

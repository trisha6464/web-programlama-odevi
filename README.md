# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No / Ad Soyad:** B241210055 - Ayşegül Ülker
- **Ders Grubu:** B
- **GitHub:** https://github.com/trisha6464/web-programlama-odevi

---

## Proje Hakkında

Bu proje, **ASP.NET Core MVC (.NET 10)** kullanılarak geliştirilmiş çok rollü bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

Uygulama; MVC web arayüzü, REST API ve **Model Context Protocol (MCP)** sunucusunu tek bir `Services` iş mantığı katmanı üzerinde birleştirir:

- **Teknoloji Yığını:** ASP.NET Core MVC (.NET 10), C#, SQLite, Entity Framework Core (Code First + Migration) + LINQ, ASP.NET Core Identity, `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore`, `ModelContextProtocol.AspNetCore`, Bootstrap 5, jQuery ve `jquery-validation`.
- **Katmanlı Yapı:** Tüm iş kuralları (çakışma kontrolü, klinik/veteriner çalışma saatleri, sahiplik doğrulaması, fotoğraf güvenliği, ciro hesaplama) yalnızca `VetKlinik.Web/Services` katmanında bulunur. MVC controller'lar, REST API controller'lar (`Controllers/Api`) ve MCP araçları (`Mcp/VetMcpTools.cs`) bu ortak servisleri çağırır.
- **Kültür ve Doğrulama:** `tr-TR` yerelleştirmesi, `TrOndalikModelBinder` + `jquery-validation` ondalık virgül/nokta uyumu, özel tarih doğrulama öznitelikleri (`BugunVeyaGecmisTarih`, `BugunVeyaGelecekTarih`, `SonrakiTarih`), tüm MVC POST işlemlerinde AntiForgery koruması ve özel `404` / `403` / genel hata sayfaları içerir.

---

## Kurulum

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/)

### Çalıştırma Adımları

1. Depoyu klonlayın ve proje dizinine geçin:
   ```bash
   git clone https://github.com/trisha6464/web-programlama-odevi.git
   cd web-programlama-odevi
   ```

2. Bağımlılıkları geri yükleyin ve çözümü derleyin:
   ```bash
   dotnet restore VetKlinik.slnx
   dotnet build VetKlinik.slnx
   ```

3. Uygulamayı başlatın (`DbSeeder.MigrateAndSeedAsync` başlangıçta SQLite veritabanını otomatik migrate eder ve örnek verileri yükler):
   ```bash
   dotnet run --project VetKlinik.Web
   ```

4. Tarayıcıdan erişim adresleri (`VetKlinik.Web/Properties/launchSettings.json`):
   - **HTTPS:** `https://localhost:7079`
   - **HTTP:** `http://localhost:5296`
   - **OpenAPI JSON:** `/openapi/v1.json`
   - **Scalar API Dokümantasyonu:** `/scalar/v1`
   - **MCP Sunucusu (Stateless Streamable HTTP):** `/mcp`

---

## Demo Hesaplar ve Rol Yetki Matrisi

Uygulama ilk çalıştırmada `DbSeeder` aracılığıyla aşağıdaki örnek hesapları, 1 kliniği (7 günlük çalışma saatiyle), 6 hizmeti, 5 uzmanlığı, 2 veterineri (uzmanlık/hizmet/müsaitlik atamalarıyla), 5 evcil hayvanı, aşı kayıtlarını ve raporların dolu görünmesi için 6 tamamlanmış + 2 yaklaşan randevuyu otomatik olarak oluşturur.

### Demo Hesaplar

| Rol | E-posta | Şifre | Açıklama |
| --- | --- | --- | --- |
| **Admin** | `B241210055@ogr.sakarya.edu.tr` | `sau` | Sistem yöneticisi (tüm klinik, hizmet, veteriner, hayvan, randevu ve rapor yönetimi) |
| **Veteriner** | `ahmet.yilmaz@patikavetklinik.com` | `vet123` | Uzm. Vet. Hek. Ahmet Yılmaz |
| **Veteriner** | `zeynep.kaya@patikavetklinik.com` | `vet123` | Vet. Hek. Zeynep Kaya |
| **Üye** | `ayse.demir@vetklinik.local` | `uye123` | Ayşe Demir (Pamuk, Karabaş) |
| **Üye** | `mehmet.can@vetklinik.local` | `uye123` | Mehmet Can (Mırnav, Boncuk) |
| **Üye** | `elif.sahin@vetklinik.local` | `uye123` | Elif Şahin (Paşa) |

> Not: Demo şifreleri `appsettings` / `Seed:AdminSifre`, `Seed:DemoVeterinerSifre`, `Seed:DemoUyeSifre` anahtarlarıyla yapılandırılabilir.

### Rol Yetki Matrisi

| Özellik / Ekran | Ziyaretçi | Üye (`Uye`) | Veteriner (`Veteriner`) | Yönetici (`Admin`) |
| --- | :---: | :---: | :---: | :---: |
| Ana Sayfa, Hizmetler & Hekimler | Evet | Evet | Evet | Evet |
| Kayıt Ol / Giriş Yap / Profil & MCP Anahtarı | Giriş/Kayıt | Evet | Evet | Evet |
| Kendi Evcil Hayvanları & Fotoğraf Yükleme | Hayır | Evet | Hayır | Tüm Hayvanlar |
| Aşı Kayıtları Görüntüleme / Ekleme | Hayır | Kendi Hayvanları | Randevulu Hastalar | Tüm Hayvanlar |
| Randevu Alma (jQuery AJAX) & İptal Etme | Hayır | Kendi Hayvanları | Hayır | Hayır |
| Randevu Onay / Ret / Muayene Notu ile Tamamlama | Hayır | Hayır | Kendi Randevuları | Onay / Ret / Düzenle / Sil |
| Klinik, Hizmet, Uzmanlık, Veteriner Yönetimi | Hayır | Hayır | Hayır | Evet |
| Hizmet Ciro Raporu (`/Admin/Rapor`) | Hayır | Hayır | Hayır | Evet |
| REST API (`/api/hayvanlar/{id}/asi-gecmisi`, `POST /api/randevular`) | Hayır (`401`) | Sahibi (`200`/`201`) | `403` | Aşı Geçmişi (`200`) |
| REST API (`GET /api/raporlar/hizmet-ciro`) | Hayır (`401`) | `403` | `403` | Evet (`200`) |
| MCP Sunucusu (`/mcp`, Bearer Anahtarı ile) | Hayır (`401`) | Kendi Verisi | Kendi Verisi | Kendi Verisi |

---

## Veritabanı Modeli ve ER Diyagramı

Veritabanı SQLite (`vetklinik.db`) üzerinde Entity Framework Core Code First yaklaşımıyla modellenmiştir (`VetKlinik.Web/Data/AppDbContext.cs`).

- İlişkilerde veri bütünlüğü için `DeleteBehavior.Restrict` kullanılmıştır.
- SQLite üzerinde `Sum` / toplama işlemlerinin sorunsuz çalışması için `Hizmet.Ucret` ve `Randevu.Ucret` alanları `HasConversion<double>()` ile yapılandırılmıştır.
- MCP erişim anahtarı düz metin olarak saklanmaz; SHA-256 özeti `ApplicationUser.McpAnahtarHash` alanında indekslenir.

```mermaid
erDiagram
    ApplicationUser ||--o| Veteriner : "hesap"
    ApplicationUser ||--o{ EvcilHayvan : "sahip olur"
    Klinik ||--o{ KlinikCalismaSaati : "calisma saatleri"
    Klinik ||--o{ Veteriner : "calistirir"
    Veteriner ||--o{ VeterinerUzmanlik : "uzmanliklar"
    Uzmanlik ||--o{ VeterinerUzmanlik : "atanir"
    Veteriner ||--o{ VeterinerHizmet : "verir"
    Hizmet ||--o{ VeterinerHizmet : "sunulur"
    Veteriner ||--o{ MusaitlikSaati : "musaitlik"
    EvcilHayvan ||--o{ AsiKaydi : "asi kayitlari"
    EvcilHayvan ||--o{ Randevu : "randevular"
    Hizmet ||--o{ Randevu : "hizmet"
    Veteriner ||--o{ Randevu : "bakar"

    ApplicationUser {
        string Id PK
        string AdSoyad
        string Email
        string Telefon
        string McpAnahtarHash
        datetime McpAnahtarOlusturmaZamani
    }

    Klinik {
        int Id PK
        string Ad
        string Adres
        string Telefon
        string Eposta
        string Aciklama
    }

    KlinikCalismaSaati {
        int Id PK
        int KlinikId FK
        int Gun
        time Acilis
        time Kapanis
        bool Kapali
    }

    Hizmet {
        int Id PK
        string Ad
        int SureDakika
        double Ucret
        string Aciklama
        bool Aktif
    }

    Uzmanlik {
        int Id PK
        string Ad
        string Aciklama
    }

    Veteriner {
        int Id PK
        int KlinikId FK
        string ApplicationUserId FK
        string AdSoyad
        string Unvan
    }

    MusaitlikSaati {
        int Id PK
        int VeterinerId FK
        int Gun
        time Baslangic
        time Bitis
    }

    EvcilHayvan {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        double Kilo
        string FotoYolu
    }

    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
    }

    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        datetime BaslangicZamani
        datetime BitisZamani
        int SureDakika
        double Ucret
        int Durum
        string RedNedeni
        string MuayeneNotu
        datetime OlusturmaZamani
    }
```

### Temel Varlıklar
1. **`Klinik` & `KlinikCalismaSaati`:** Kliniğin iletişim bilgileri ve haftanın her günü için açılış/kapanış/kapalı bilgisi (`(KlinikId, Gun)` benzersiz indeks).
2. **`Hizmet`:** Sunulan veterinerlik hizmetleri, dakika cinsinden süresi ve ücreti (`SureDakika`, `Ucret`, `Aktif`).
3. **`Uzmanlik` & `VeterinerUzmanlik`:** Veteriner uzmanlık alanları ve çoka-çok ilişki tablosu.
4. **`Veteriner`, `VeterinerHizmet` & `MusaitlikSaati`:** Identity kullanıcısına bağlı veteriner profilleri, verebildikleri hizmetler ve haftalık çalışma aralıkları.
5. **`EvcilHayvan`:** Üyelere ait hasta kayıtları; yalnızca `.jpg`/`.jpeg`/`.png` (maks. 2 MB, magic-bytes doğrulamalı, GUID adıyla `wwwroot/uploads/pets` altında saklanan) fotoğraf desteği.
6. **`AsiKaydi`:** Evcil hayvanlara uygulanan aşılar ve sonraki doz takibi (30 gün içi yaklaşan ve süresi geçmiş dozlar vurgulanır).
7. **`Randevu` (`RandevuDurum`):** `Bekliyor (0)`, `Onaylandi (1)`, `Reddedildi (2)`, `Tamamlandi (3)`, `IptalEdildi (4)` durumları; `(VeterinerId, BaslangicZamani, BitisZamani)` indeksli.

---

## REST API

Tüm API uçları `VetKlinik.Web/Controllers/Api/` altında `[ApiController]` ile tanımlanmıştır, doğrudan entity yerine `Dtos/` altındaki DTO sınıflarını döndürür ve `/scalar/v1` adresinden etkileşimli olarak test edilebilir. Hazır HTTP istekleri için kök dizindeki [api-ornekleri.http](api-ornekleri.http) dosyası kullanılabilir.

### Uç Nokta Özeti

| Metot | Yol | Yetki | Durum Kodları | Açıklama |
| --- | --- | --- | --- | --- |
| `GET` | `/api/veterinerler?uzmanlik=` | Anonim | `200` | Veteriner listesi (isteğe bağlı uzmanlık filtresi) |
| `GET` | `/api/veterinerler/{id}` | Anonim | `200`, `404` | Veteriner detayı, hizmetleri ve müsaitlik saatleri |
| `GET` | `/api/hizmetler` | Anonim | `200` | Aktif hizmet listesi |
| `GET` | `/api/randevular/uygun-saatler?hizmetId=&tarih=&veterinerId=` | Anonim | `200`, `400`, `404` | Klinik, müsaitlik ve çakışma kontrollü uygun randevu saatleri |
| `GET` | `/api/hayvanlar/{id}/asi-gecmisi` | `Uye` (sahibi) veya `Admin` | `200`, `401`, `403`, `404` | Hayvanın geçmiş, yaklaşan (30 gün içi) ve tüm aşı kayıtları |
| `POST` | `/api/randevular` | `Uye` | `201`, `400`, `401`, `403`, `404`, `409` | Yeni randevu oluşturma (çakışmada `409 Conflict`) |
| `GET` | `/api/raporlar/hizmet-ciro?baslangic=&bitis=` | `Admin` | `200`, `400`, `401`, `403` | Hizmet bazlı randevu sayısı ve ciro raporu (`GroupBy`) |

### Örnek İstek ve Cevaplar

#### 1. Uzmanlığa Göre Veteriner Listeleme
```http
GET /api/veterinerler?uzmanlik=Cerrahi
Accept: application/json
```
**Yanıt (`200 OK`):**
```json
[
  {
    "id": 1,
    "adSoyad": "Ahmet Yılmaz",
    "unvan": "Uzm. Vet. Hek.",
    "klinikAdi": "Patika Veteriner Kliniği",
    "uzmanliklar": ["Cerrahi", "Koruyucu Hekimlik", "İç Hastalıkları"],
    "hizmetler": ["Aşı", "Check-Up", "Diş Temizliği", "Kısırlaştırma", "Muayene", "Tıraş ve Bakım"]
  }
]
```

#### 2. Uygun Saatleri Sorgulama
```http
GET /api/randevular/uygun-saatler?hizmetId=1&tarih=2026-12-15&veterinerId=1
Accept: application/json
```
**Yanıt (`200 OK`):**
```json
{
  "uygun": true,
  "bilgiMesaji": null,
  "sureDakika": 30,
  "saatler": [
    {
      "veterinerId": 1,
      "veterinerAdSoyad": "Uzm. Vet. Hek. Ahmet Yılmaz",
      "baslangic": "09:00",
      "bitis": "09:30"
    }
  ]
}
```

#### 3. Randevu Oluşturma (`201 Created` / `409 Conflict`)
```http
POST /api/randevular
Content-Type: application/json

{
  "evcilHayvanId": 1,
  "hizmetId": 1,
  "veterinerId": 1,
  "tarih": "2026-12-15",
  "saat": "10:00"
}
```
**Başarılı Yanıt (`201 Created`):**
```json
{
  "id": 9,
  "evcilHayvanId": 1,
  "hizmetId": 1,
  "veterinerId": 1,
  "baslangicZamani": "2026-12-15T10:00:00",
  "bitisZamani": "2026-12-15T10:30:00",
  "sureDakika": 30,
  "ucret": 600,
  "durum": "Bekliyor",
  "mesaj": "Randevu talebiniz oluşturuldu."
}
```
**Çakışma Yanıtı (`409 Conflict`):**
```json
{
  "mesaj": "Seçilen saat aralığı veterinerin başka bir randevusuyla çakışmaktadır."
}
```

#### 4. Hizmet Bazlı Ciro Raporu (`Admin`)
```http
GET /api/raporlar/hizmet-ciro?baslangic=2026-01-01&bitis=2026-12-31
Accept: application/json
```
**Yanıt (`200 OK`):**
```json
{
  "baslangic": "2026-01-01T00:00:00",
  "bitis": "2026-12-31T00:00:00",
  "toplamRandevu": 7,
  "toplamCiro": 5000,
  "hizmetler": [
    {
      "hizmetId": 4,
      "hizmetAd": "Diş Temizliği",
      "randevuSayisi": 1,
      "tamamlananSayisi": 1,
      "onayliSayisi": 0,
      "toplamCiro": 1500
    }
  ]
}
```

---

## MCP Araçları

Proje, `ModelContextProtocol.AspNetCore` paketi ile `/mcp` adresinde **stateless Streamable HTTP** MCP sunucusu sunar (`VetKlinik.Web/Mcp/VetMcpTools.cs`).

### Kimlik Doğrulama
1. Kullanıcı oturum açtıktan sonra **Profilim** (`/Account/Profil`) sayfasından **"MCP Erişim Anahtarı Üret"** butonuna tıklar.
2. Üretilen `vk_...` anahtarı kullanıcıya **yalnızca bir kez** gösterilir; veritabanında yalnızca SHA-256 özeti (`McpAnahtarHash`) saklanır.
3. MCP istemcisi her istekte `Authorization: Bearer <anahtar>` başlığını gönderir. `McpBearerAuthenticationHandler` anahtarı doğrular ve kullanıcıyı `HttpContext.User` içerisine yerleştirir; böylece araçlar yalnızca oturum sahibinin verilerine erişir.

### Tanımlı Araçlar

| Araç Adı | Tür | Parametreler | Açıklama |
| --- | --- | --- | --- |
| `uygun_saatler` | Salt okunur | `hizmetId` (`int`), `tarih` (`string`, `yyyy-MM-dd`), `veterinerId` (`int?`) | Hizmet ve tarihe göre uygun randevu saatlerini döndürür. |
| `asi_takvimi` | Salt okunur | `hayvanAdi` (`string`) | Yalnızca giriş yapan kullanıcının hayvanları arasında adına göre arama yapıp geçmiş/yaklaşan aşı takvimini getirir. |
| `randevu_olustur` | Veri yazan | `hayvanAdi` (`string`), `hizmetId` (`int`), `veterinerId` (`int`), `baslangicZamani` (`string`) | Kullanıcının hayvanı için `Bekliyor` durumunda randevu oluşturur; çakışma veya kural ihlalinde nedenini metin olarak döndürür. |
| `randevularim` | Salt okunur | - | Giriş yapan kullanıcının kendi evcil hayvanlarına ait tüm randevuları listeler. |

### Örnek MCP İsteği (`tools/call`)
```http
POST /mcp
Authorization: Bearer vk_ornek_anahtar
Content-Type: application/json
Accept: application/json, text/event-stream

{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "tools/call",
  "params": {
    "name": "randevularim",
    "arguments": {}
  }
}
```

---

## Ekran Görüntüleri

> Ekran görüntülerini `docs/screenshots/` klasörü altına ekleyip aşağıdaki bağlantılarla birlikte yayınlayabilirsiniz.

### Ana Sayfa
![Ana Sayfa](docs/screenshots/ana-sayfa.png)

### Hizmetlerimiz
![Hizmetlerimiz](docs/screenshots/hizmetlerimiz.png)

### Üye Evcil Hayvan Detayı ve Aşı Rozetleri
![Üye Evcil Hayvan Detayı ve Aşı Rozetleri](docs/screenshots/hayvan-asi-detay.png)

### Üye jQuery AJAX Randevu Alma Ekranı
![Üye jQuery AJAX Randevu Alma Ekranı](docs/screenshots/randevu-al.png)

### Veteriner Randevu Onay ve Muayene Notu Ekranı
![Veteriner Randevu Onay ve Muayene Notu Ekranı](docs/screenshots/veteriner-randevu.png)

### Admin Paneli ve Hizmet Ciro Raporu (`fetch`)
![Admin Paneli ve Hizmet Ciro Raporu](docs/screenshots/admin-raporlar.png)

### Scalar API Dokümantasyonu (`/scalar/v1`)
![Scalar API Dokümantasyonu](docs/screenshots/scalar-api.png)

### Profil Sayfası (MCP Erişim Anahtarı Üretimi)
![Profil Sayfası MCP Erişim Anahtarı Üretimi](docs/screenshots/mcp-anahtar.png)

### MCP Inspector (`tools/list` ve `randevu_olustur` Çağrısı)
![MCP Inspector](docs/screenshots/mcp-inspector.png)

# JWT Kimlik Doğrulama Sistemi

Bu proje, C# ve ASP.NET Core kullanarak JWT (JSON Web Token) tabanlı kimlik doğrulama sistemi içerir.

## Özellikler

- ✅ Kullanıcı kayıt ve giriş sistemi
- ✅ JWT token oluşturma ve doğrulama
- ✅ Entity Framework ile veritabanı entegrasyonu
- ✅ Şifre hashleme (BCrypt)
- ✅ Korumalı endpoint'ler
- ✅ Swagger API dokümantasyonu

## Proje Yapısı

```
JwtAuth/
├── Controllers/
│   ├── AuthController.cs          # Kimlik doğrulama endpoint'leri
│   └── ProtectedController.cs     # Korumalı endpoint örneği
├── Models/
│   ├── User.cs                    # Kullanıcı modeli
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── Program.cs                     # Uygulama konfigürasyonu
├── appsettings.json              # Uygulama ayarları
└── JwtAuth.csproj                # Proje dosyası
```

## Kurulum

### 1. Gereksinimler

- .NET 8.0 SDK
- SQL Server LocalDB (veya SQL Server)
- Visual Studio 2022 veya VS Code

### 2. Projeyi Çalıştırma

```bash
# Projeyi klonlayın
git clone <repository-url>
cd jwt

# NuGet paketlerini yükleyin
dotnet restore

# Veritabanını oluşturun
dotnet ef database update

# Uygulamayı çalıştırın
dotnet run
```

### 3. Veritabanı Kurulumu

Entity Framework migrations kullanarak veritabanını oluşturun:

```bash
# Migration oluşturun
dotnet ef migrations add InitialCreate

# Veritabanını güncelleyin
dotnet ef database update
```

## API Kullanımı

### Base URL
```
https://localhost:7000/api
```

### 1. Kullanıcı Kayıt

**POST** `/api/auth/register`

```json
{
  "email": "user@example.com",
  "password": "password123"
}
```

**Yanıt:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "user@example.com"
  },
  "message": "Kayıt başarılı."
}
```

### 2. Kullanıcı Giriş

**POST** `/api/auth/login`

```json
{
  "email": "user@example.com",
  "password": "password123"
}
```

**Yanıt:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "user@example.com"
  },
  "message": "Giriş başarılı."
}
```

### 3. Korumalı Endpoint'e Erişim

**GET** `/api/protected`

**Headers:**
```
Authorization: Bearer <your-jwt-token>
```

**Yanıt:**
```json
{
  "message": "Bu korumalı bir endpoint'tir.",
  "userId": "1",
  "userEmail": "user@example.com",
  "timestamp": "2024-01-01T12:00:00Z"
}
```

## Test Kullanıcısı

Uygulama ilk çalıştırıldığında otomatik olarak bir test kullanıcısı oluşturulur:

- **Email:** admin@example.com
- **Şifre:** admin123

## JWT Konfigürasyonu

`appsettings.json` dosyasında JWT ayarları:

```json
{
  "JwtSettings": {
    "SecretKey": "BuCokGizliVeUzunBirAnahtarOlmalidirEnAz32Karakter",
    "Issuer": "JwtAuthApp",
    "Audience": "JwtAuthUsers",
    "ExpirationMinutes": 60
  }
}
```

## Güvenlik Özellikleri

- **Şifre Hashleme:** BCrypt kullanılarak şifreler güvenli şekilde hashlenir
- **JWT Token:** Güvenli token oluşturma ve doğrulama
- **CORS:** Cross-origin istekler için güvenlik
- **HTTPS:** Güvenli iletişim protokolü

## Swagger Dokümantasyonu

Uygulama çalıştırıldığında Swagger UI'a şu adresten erişebilirsiniz:

```
https://localhost:7000/swagger
```

## Geliştirme Notları

### Yeni Endpoint Ekleme

Korumalı bir endpoint oluşturmak için:

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize] // JWT doğrulaması gerektirir
public class YourController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        // Korumalı kod buraya
        return Ok();
    }
}
```

### Rol Tabanlı Yetkilendirme

Belirli roller için endpoint koruması:

```csharp
[HttpGet("admin")]
[Authorize(Roles = "Admin")]
public IActionResult AdminOnly()
{
    return Ok("Sadece admin kullanıcılar");
}
```

## Sorun Giderme

### Veritabanı Bağlantı Hatası

1. SQL Server LocalDB'nin çalıştığından emin olun
2. `appsettings.json` dosyasındaki connection string'i kontrol edin
3. Migration'ları yeniden çalıştırın: `dotnet ef database update`

### JWT Token Hatası

1. `appsettings.json` dosyasındaki SecretKey'in en az 32 karakter olduğundan emin olun
2. Token'ın süresinin dolmadığını kontrol edin
3. Authorization header'ının doğru formatta olduğundan emin olun: `Bearer <token>`

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

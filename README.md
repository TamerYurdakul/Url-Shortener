# URL Shortener App

Basit bir ASP.NET Core 8.0 URL kısaltma uygulaması. ASP.NET Core Identity ile kimlik doğrulama ve roller (Admin) içerir.

## Gereksinimler
- .NET 8 SDK
- SQL Server LocalDB (Visual Studio ile gelir)

## Çalıştırma
1. Depoyu klonlayın:
   ```bash
   git clone <sizin-repo-urliniz>
   cd "Url Shortener App"
   ```
2. Veritabanını oluşturun (EF Core migration mevcut):
   - Uygulama ilk çalıştırmada veritabanını oluşturur. İsterseniz `dotnet ef database update` de kullanabilirsiniz.
3. Uygulamayı başlatın:
   ```bash
   dotnet run --project "Url Shortener App/Url Shortener App.csproj"
   ```
4. Tarayıcıdan açın: `https://localhost:xxxx`

## Admin Kullanıcı (Seed)
`Program.cs` içinde başlangıçta Admin rolü ve kullanıcı seed edilir. Varsayılanlar:
- Email: `admin@example.com`
- Parola: `Admin!12345`

Geliştirmede bunları User Secrets veya `appsettings.Development.json` üzerinden `Admin:Email` ve `Admin:Password` ile değiştirebilirsiniz.

## Önemli Tablolar
- `ShortUrls`: Kısaltılmış linkler
- `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`: Kimlik tabloları

## Lisans
Bu proje eğitim/demonstrasyon amaçlıdır.

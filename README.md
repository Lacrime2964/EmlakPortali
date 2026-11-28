# Emlak Portalı

İnternet Programcılığı I ara sınav projesi. ASP.NET Core MVC (.NET 7), SQL Server ve Bootstrap 5 kullanır.

## Visual Studio 2022 ile kurulum

1. `EmlakPortali.sln` çözümünü açın. Bilgisayarda ASP.NET Core 7 çalışma zamanı ve SQL Server gerekir.
2. `appsettings.json` içindeki `SqlCon` bağlantısını SQL Server örneğinize göre ayarlayın. Varsayılan ayar `localhost` ve Windows kimlik doğrulaması kullanır.
3. **Araçlar → NuGet Paket Yöneticisi → Paket Yöneticisi Konsolu** penceresinde varsayılan proje olarak **EmlakPortali** seçip `Update-Database` çalıştırın. Bu işlem tabloları ve örnek ilanları oluşturur.
4. Terminali proje klasöründe açıp yönetici hesabını kendi bilgisayarınızda tanımlayın:

   ```powershell
   dotnet user-secrets set "Admin:UserName" "admin"
   dotnet user-secrets set "Admin:Password" "<kendi-parolanız>"
   ```

   Hesap bilgileri Git deposuna yüklenmez. Komut satırında EF kullanmak için `dotnet tool restore` ardından `dotnet ef database update` çalıştırılabilir.
5. Visual Studio'da **https** profilini seçip projeyi başlatın. Yönetici hesabıyla giriş yapın.

## Vize gösterimi

- **Kategoriler** üzerinden bir kategori ekleyin ve düzenleyin.
- **İlanlar** sayfasında bu kategoriyle bir ilan ekleyin ve düzenleyin.
- İlan formunda isteğe bağlı olarak en fazla 5 MB boyutunda tek JPG veya PNG fotoğrafı yükleyin. Fotoğrafı kaydetmeden önce önizleyebilir, kaydettikten sonra ilan listesinde görebilirsiniz.
- İlan listesindeki kategori filtresini değiştirin. AJAX yalnızca tablonun satırlarını yeniler.
- İlan varken kategoriyi silmeyi deneyin. Önce ilanı silin, ardından kategoriyi silin.
- Çıkış yaptıktan sonra ilan veya kategori sayfasını açmayı deneyin. Giriş sayfasına yönlendirilirsiniz.

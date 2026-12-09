# SCARP AUTO FARM

Windows 10/11 için Metin2 TR Ezel oyuncularına yönelik oyun dışı farm oturumu, kazanç ve envanter takip uygulaması.

> Güvenli kullanım: Oyun belleği okunmaz, paket gönderilmez, anti-cheat atlatılmaz ve karakter otomatik kontrol edilmez. Tüm veriler kullanıcı tarafından girilir.

## Özellikler
- Farm oturumu kronometresi, karakter ve bölge notları
- Yang gelir/gider ve toplam, günlük, son 7 gün net kazanç istatistikleri
- Oturum geçmişi ve yerel kayıt
- Envanter ve iksir miktarı takibi; minimum miktar uyarısı
- Uygulama açılışında otomatik güncelleme denetimi ve manuel kontrol
- GitHub Releases üzerinden sürüm notlarını görme, paketi indirme ve SHA-256 özeti mevcutsa doğrulama
- Güncelleme sırasında uygulamayı kapatıp dosyaları yenileme ve yeniden başlatma
- Her ana dal güncellemesinde Windows x64 sürümünü otomatik yayımlayan GitHub Actions

## Teknoloji ve veri
- C# / WPF / .NET 8
- Windows x64 self-contained yayın; hedef bilgisayarda ayrıca .NET kurulumu gerektirmez
- Oturum verisi: `%LOCALAPPDATA%\SCARP\AutoFarm\sessions.json`
- Envanter verisi: `%LOCALAPPDATA%\SCARP\AutoFarm\inventory.json`

## İndirme ve güncelleme
En son Windows paketini GitHub Releases sayfasından indirebilirsin. Uygulama açıldığında sürümü otomatik denetler; ayrıca Güncelleme Merkezi içinden elle kontrol edebilir ve yeni sürümü uygulamanın içinden kurabilirsin.

İlk kurulumda ZIP dosyasını yazma iznin olan bir klasöre çıkar (ör. `%LOCALAPPDATA%\Programs\SCARP-AutoFarm`) ve `SCARP.AutoFarm.exe` dosyasını çalıştır. Program Files gibi yönetici izni isteyen klasörlerde uygulama içi güncelleme başarısız olabilir.

## Geliştirme
Windows 10/11 ve .NET 8 SDK:
```powershell
dotnet restore .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
dotnet build .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj -c Release
dotnet run --project .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
```

## Yol haritası
- [x] Premium WPF dashboard
- [x] Oturum kronometresi ve geçmiş
- [x] Yang gelir-gider / günlük / haftalık özet
- [x] Envanter ve iksir takibi / kritik seviye göstergesi
- [x] Uygulama içi GitHub güncelleme denetimi ve indirme
- [x] Windows x64 yayın otomasyonu
- [ ] İstatistik grafikleri ve dışa aktarma
- [ ] Hatırlatıcı bildirimleri ve kullanıcı ayarları
- [ ] Otomatik testler ve imzalı kurulum paketi

SCARP • Built for focused farming.

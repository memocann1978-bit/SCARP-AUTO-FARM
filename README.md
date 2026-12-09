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
- GitHub Actions ile Windows x64 derleme ve sürüm paketi oluşturma

## Teknoloji ve veri
- C# / WPF / .NET 8
- Windows x64 self-contained yayın; hedef bilgisayarda ayrıca .NET kurulumu gerektirmez
- Oturum verisi: `%LOCALAPPDATA%\SCARP\AutoFarm\sessions.json`
- Envanter verisi: `%LOCALAPPDATA%\SCARP\AutoFarm\inventory.json`

## Geliştirme
Windows 10/11 ve .NET 8 SDK:
```powershell
dotnet restore .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
dotnet build .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj -c Release
dotnet run --project .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
```

## Windows sürümü yayınlama
Her `v*` etiketi bir GitHub Release üretir:
```powershell
git tag v0.2.0
git push origin v0.2.0
```
Release workflow `SCARP-AutoFarm-win-x64.zip` paketini oluşturur. Uygulama içi güncelleyici paketi GitHub Releases API üzerinden bulur ve indirir. Güncelleyicinin dosyaları değiştirebilmesi için uygulamayı yazma izni olan bir klasörde çalıştır; örneğin `%LOCALAPPDATA%\Programs\SCARP-AutoFarm`. Program Files gibi yönetici izni isteyen konumlarda güncelleme başarısız olabilir.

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

# SCARP AUTO FARM

Windows için Metin2 TR Ezel oyuncularına yönelik oyun dışı farm takip ve analiz yardımcısı.

> Bu proje oyun istemcisine müdahale etmez; oyun belleğini okumaz, paket göndermez, anti-cheat atlatmaz ve karakteri otomatik kontrol etmez. Oturum, Yang ve kişisel not takibi sağlar.

## Teknoloji
- C# / WPF
- .NET 8 (Windows)
- Yerel JSON dosyası ile oturum saklama

## İlk sürüm özellikleri
- Farm oturumu başlatma / bitirme ve kronometre
- Karakter ve farm bölgesi notları
- Yang gelir-gider ve net kazanç hesabı
- Son oturumların yerel geçmişi
- Veriler `%LOCALAPPDATA%\SCARP\AutoFarm\sessions.json` altında saklanır

## Geliştirme
Windows 10/11 üzerinde .NET 8 SDK ve Windows Desktop Runtime gerekir.

```powershell
dotnet build .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
dotnet run --project .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj
```

## Yayınlama
```powershell
dotnet publish .\src\Scarp.AutoFarm\Scarp.AutoFarm.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

Çıktı `src/Scarp.AutoFarm/bin/Release/net8.0-windows/win-x64/publish/` altında oluşur.

## Yol haritası
- [x] İlk WPF dashboard
- [x] Oturum kronometresi ve geçmiş
- [x] Yang gelir-gider takibi
- [ ] Günlük / haftalık istatistik grafikleri
- [ ] Envanter ve iksir için manuel takip / hatırlatıcılar
- [ ] Bildirim ve ayarlar ekranı
- [ ] Otomatik testler ve CI derlemesi

SCARP • Built for focused farming.

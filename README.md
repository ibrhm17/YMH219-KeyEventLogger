# YMH219-KeyEventLogger

C# Windows Forms ile hazırlanmış, kullanıcının başlattığı yerel bir klavye olayı gösterimi. Uygulama yalnızca kendi penceresi odaktayken `KeyDown` olaylarını ve tuş adlarını gösterir; yazılan metni kaydetmez.

## Kullanılan teknoloji

- C# ve .NET 10 (`net10.0-windows`)
- Windows Forms
- `KeyPreview`, `KeyDown` ve `KeyUp` form olayları
- Yerel `.txt` dışa aktarımı için `System.IO`
- Harici NuGet paketi kullanılmıyor

## Kurulum ve çalıştırma

Gereksinimler: Windows ve .NET 10 SDK veya Visual Studio'da .NET masaüstü geliştirme iş yükü.

```powershell
git clone https://github.com/ibrhm17/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet restore YMH219.KeyEventLogger.csproj
dotnet run --project YMH219.KeyEventLogger.csproj
```

Visual Studio'da `YMH219.KeyEventLogger.csproj` dosyasını açıp **F5** tuşuyla da çalıştırabilirsiniz.

## Temel özellikler

- Kayıt kullanıcı **Kaydı Başlat** düğmesine basana kadar kapalıdır.
- Aktif pencere içindeki tuş basımları zaman damgası ve tuş adıyla listelenir.
- Aynı tuş basılı tutulduğunda oluşan tekrarlı `KeyDown` olayları tek kayıt olarak ele alınır.
- Olay sayısı, farklı tuş sayısı ve oturum süresi arayüzde gösterilir.
- **Kaydı Durdur** yeni olayların eklenmesini durdurur; **Temizle** mevcut oturum listesini siler.
- Kullanıcı isterse görünen oturum kayıtlarını `.txt` dosyasına aktarabilir. Otomatik dosya oluşturulmaz.

## Ekran görüntüleri

### Başlangıç ekranı

![Kayıt kapalı başlangıç ekranı](docs/screenshots/ready-screen.jpg)

### Kayıt ekranı

![Kayıt açık ve olay listesi dolu ekran](docs/screenshots/recording-screen.jpg)

## Gizlilik sınırı ve bilinen sınırlamalar

- Uygulama global klavye kancası kullanmaz; yalnızca kendi penceresi odaktayken form olaylarını işler. Pencere odaktan çıktığında olay kaydı yapılmaz.
- Tuş adları ve zaman damgaları gösterilir; yazılan karakter dizisi, parola veya başka uygulamalardaki girişler toplanmaz.
- Arka planda otomatik başlatma, ağ üzerinden aktarım ve gizli kayıt bulunmaz.
- Kayıt yalnızca uygulama açıkken bellekte tutulur. Dosyaya yazma sadece kullanıcı **TXT Kaydet** düğmesine basıp konum seçtiğinde gerçekleşir.
- Uygulama Windows masaüstünde tek kullanıcıyla çalışan eğitim amaçlı bir gösterimdir.
- Derleme klasörleri (`bin/`, `obj/`, `.vs/`) `.gitignore` ile depoya eklenmez.

## Öğrenci bilgileri

- **Ad Soyad:** İbrahim Yıldırım
- **Öğrenci numarası:** 250541040

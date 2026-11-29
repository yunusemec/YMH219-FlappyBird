# YMH219 - Flappy Bird

Windows Forms ile sıfırdan yazılmış, `Timer` tabanlı oyun döngüsü ve `OnPaint`
çizimi kullanan bir Flappy Bird klonu. Kuş yer çekimiyle düşer, SPACE ile zıplar;
sağdan gelen boru çiftlerinin arasından geçtikçe skor artar.

Ders: YMH219 Nesne Tabanlı Programlama — kalıtım, enum, olaylar (event),
oyun döngüsü ve `Rectangle.IntersectsWith` ile çarpışma denetimi.

## Kullanılan teknolojiler

| Teknoloji | Sürüm / Not |
| --- | --- |
| C# | 12 |
| .NET | 8.0 (`net8.0-windows`) |
| Windows Forms | `UseWindowsForms=true` |
| Çizim | `System.Drawing` (GDI+), çift tamponlu özel `Panel` |
| Nullable referans tipleri | Açık |
| NuGet paketi | **Yok** — yalnızca .NET temel kütüphaneleri |

## Kurulum ve çalıştırma

### `dotnet` komut satırı ile

```bash
git clone https://github.com/yunusemec/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet build
dotnet run
```

### Visual Studio ile

1. `FlappyBird.csproj` dosyasını Visual Studio 2022 ile açın.
2. ".NET Masaüstü Geliştirme" iş yükü kurulu olmalıdır.
3. `F5` ile çalıştırın.

> Gereksinim: .NET 8 SDK (veya çalıştırmak için .NET 8 Desktop Runtime).

## Nasıl oynanır

| Tuş / Düğme | İşlev |
| --- | --- |
| `SPACE` veya `YUKARI OK` | Oyunu başlatır ve kuşu zıplatır |
| `R` | Oyunu yeniden başlatır |
| **Yeni Oyun (R)** düğmesi | Oyunu yeniden başlatır |

## Temel özellikler

**Asgari gereksinimler**

- `DoubleBuffered` çizim yüzeyi ve `OnPaint` ile tüm sahnenin çizilmesi
- **20 ms**'lik `Timer` ile oyun döngüsü (saniyede ~50 kare)
- Yer çekimi ve SPACE / YUKARI OK ile zıplama
- **3 boru çifti** sağdan sola hareket eder; ekrandan çıkan boru, en sağdakinin
  arkasına **rastgele yeni bir boşlukla** yeniden konumlanır
- Boruya, zemine veya tavana çarpınca oyun durur; **GAME OVER** ve skor gösterilir
- Her geçilen boru için skor +1
- Başlangıçta "Başlamak için SPACE" ekranı
- Yeni Oyun düğmesi ve `R` tuşu ile yeniden başlatma
- Alt durum şeridinde anlık durum, skor ve rekor

**İsteğe bağlı olarak eklenenler**

- **En yüksek skorun dosyada saklanması**: `%AppData%\YMH219-FlappyBird\enyuksekskor.txt`.
  Uygulama açılırken okunur, rekor kırıldığında yazılır. Dosya okunamaz/yazılamazsa
  oyun çökmeden devam eder, durum şeridinde uyarı gösterilir.
- **Skor arttıkça hızlanma**: her 5 puanda bir boruların hızı 0.4 artar
  (3.0'dan başlar, en fazla 7.0 olur).
- Kuşun dikey hızına göre eğilerek çizilmesi, boru ağızlıkları, gökyüzü degradesi,
  bulutlar ve çim şeridi.
- Rekor kırıldığında "Yeni rekor!" bildirimi.

## Sınıf yapısı

| Sınıf | Sorumluluk |
| --- | --- |
| `Modeller.OyunNesnesi` | **Soyut temel sınıf.** Konum, boyut, `Sinir` (çarpışma dikdörtgeni), soyut `Guncelle()` ve `Ciz()` metotları |
| `Modeller.Kus` | `OyunNesnesi`'nden türer. Yer çekimi, zıplama, düşme hızı sınırı, başa dönme ve kuşun çizimi |
| `Modeller.Engel` | `OyunNesnesi`'nden türer. Üst/alt boru dikdörtgenleri, rastgele boşluk, sola hareket, yeniden konumlanma, `CarpistiMi()` |
| `Oyunlar.DurumTuru` | `enum`: `Bekliyor`, `Oynaniyor`, `Bitti` |
| `Oyunlar.OyunDurumu` | Skor, en yüksek skor, hız ve aşama. `SkoruArtir()`, `OyunuBitir()`, `Sifirla()` |
| `Oyunlar.Oyun` | Oyunun beyni: `Guncelle()` her adımda kuşu ve engelleri ilerletir, skoru hesaplar; `CarpismaVarMi()` çarpışmayı denetler. `SkorArtti` ve `OyunBitti` olaylarını yayınlar |
| `Oyunlar.Cizici` | Tüm çizim işleri (gökyüzü, borular, zemin, skor, GAME OVER ekranı). `IDisposable` ile yazı tiplerini serbest bırakır |
| `Servisler.SkorDeposu` | En yüksek skoru dosyadan okur / dosyaya yazar, hataları yutar |
| `Denetimler.CizimPaneli` | Çift tamponlanmış `Panel` — titremeyi önler |
| `OyunFormu` | Yalnızca arayüz: zamanlayıcı, klavye ve düğme olayları, durum şeridi |

Oyun kurallarının tamamı `Oyun` ve `OyunDurumu` sınıflarındadır; form içinde
hiçbir oyun kuralı yoktur.

### Oyun döngüsünün özeti

```csharp
private void OyunZamanlayicisi_Tick(object? sender, EventArgs e)
{
    _oyun.Guncelle();        // kuş düşer, borular ilerler, skor ve çarpışma denetlenir
    oyunAlani.Invalidate();  // panel yeniden çizilir -> Cizici.Ciz(...)
}
```

## Ekran görüntüleri

**Açılış ekranı — rekor dosyadan okunmuş (Rekor: 18)**

![Başlangıç ekranı](screenshots/01-baslangic-ekrani.png)

**Oyun oynanırken — skor 18, borular arasından geçiş**

![Oyun oynanırken](screenshots/02-oyun-oynanirken.png)

**Game Over — skor 18 ile yeni rekor**

![Game Over](screenshots/03-game-over.png)

## Bilinen sınırlamalar / geliştirme notları

- Pencere sabit boyutludur (`FixedSingle`, 500×700). Oyun alanı yeniden
  boyutlandırmayı destekleyecek şekilde yazılmıştır (`AlaniDegistir`), fakat
  dengeli bir oynanış için boyut sabit bırakılmıştır.
- Ses efekti yoktur.
- `System.Windows.Forms.Timer` düşük çözünürlüklü bir zamanlayıcıdır; sistem
  yoğunken kare hızı 50'nin altına düşebilir. Daha hassas bir döngü için
  `Stopwatch` ile geçen süreye göre (delta time) güncelleme yapılabilir.
- Rekor dosyası düz metindir; elle değiştirilebilir. Amaç oyun değil, dosya
  işlemlerini göstermektir.
- Çarpışma, kuşun kare sınırı ile boru dikdörtgenleri arasında yapılır; piksel
  düzeyinde değildir, bu yüzden kuşun yuvarlak köşeleri biraz "cömert" davranır.

## Öğrenci

**Yunus Emeç** — **235541044** — YMH219 Nesne Tabanlı Programlama

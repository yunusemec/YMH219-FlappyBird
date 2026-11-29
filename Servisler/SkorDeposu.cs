using System.Globalization;

namespace FlappyBird.Servisler;

/// <summary>
/// En yüksek skoru kullanıcının uygulama verisi klasöründeki düz metin
/// dosyasında saklar. Dosya okunamazsa oyun yine de çalışmaya devam eder.
/// </summary>
public class SkorDeposu
{
    private readonly string _dosyaYolu;

    /// <summary>Son işlemde oluşan hata; yoksa null.</summary>
    public string? SonHata { get; private set; }

    /// <summary>Skor dosyasının tam yolu.</summary>
    public string DosyaYolu => _dosyaYolu;

    /// <summary>Varsayılan konumda (AppData) bir skor deposu oluşturur.</summary>
    public SkorDeposu()
        : this(VarsayilanYol())
    {
    }

    /// <summary>Belirtilen dosya yolunda bir skor deposu oluşturur.</summary>
    public SkorDeposu(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        _dosyaYolu = dosyaYolu;
    }

    /// <summary>%AppData%\YMH219-FlappyBird\enyuksekskor.txt yolunu üretir.</summary>
    private static string VarsayilanYol()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-FlappyBird");
        return Path.Combine(klasor, "enyuksekskor.txt");
    }

    /// <summary>
    /// Kayıtlı en yüksek skoru okur.
    /// Dosya yoksa veya bozuksa 0 döner, oyun çökmez.
    /// </summary>
    public int Oku()
    {
        SonHata = null;
        try
        {
            if (!File.Exists(_dosyaYolu))
            {
                return 0;
            }

            string icerik = File.ReadAllText(_dosyaYolu).Trim();
            return int.TryParse(icerik, NumberStyles.Integer, CultureInfo.InvariantCulture, out int skor) && skor >= 0
                ? skor
                : 0;
        }
        catch (IOException hata)
        {
            SonHata = $"Rekor dosyası okunamadı: {hata.Message}";
            return 0;
        }
        catch (UnauthorizedAccessException hata)
        {
            SonHata = $"Rekor dosyasına erişim izni yok: {hata.Message}";
            return 0;
        }
    }

    /// <summary>
    /// En yüksek skoru dosyaya yazar.
    /// </summary>
    /// <returns>Yazma başarılıysa true.</returns>
    public bool Yaz(int skor)
    {
        SonHata = null;
        try
        {
            string? klasor = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            File.WriteAllText(_dosyaYolu, skor.ToString(CultureInfo.InvariantCulture));
            return true;
        }
        catch (IOException hata)
        {
            SonHata = $"Rekor kaydedilemedi: {hata.Message}";
            return false;
        }
        catch (UnauthorizedAccessException hata)
        {
            SonHata = $"Rekor dosyasına yazma izni yok: {hata.Message}";
            return false;
        }
    }
}

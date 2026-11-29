namespace FlappyBird.Oyunlar;

/// <summary>
/// Oyunun sayısal durumunu tutar: skor, en yüksek skor, hız ve aşama.
/// Çizim ve hareket mantığı içermez.
/// </summary>
public class OyunDurumu
{
    /// <summary>Engellerin başlangıç hızı.</summary>
    public const double BaslangicHizi = 3.0;

    /// <summary>Engellerin ulaşabileceği en yüksek hız.</summary>
    public const double EnYuksekHiz = 7.0;

    /// <summary>Kaç skorda bir hızın artacağı.</summary>
    public const int HizArtisAraligi = 5;

    /// <summary>Oyunun içinde bulunduğu aşama.</summary>
    public DurumTuru Durum { get; set; } = DurumTuru.Bekliyor;

    /// <summary>Bu turda geçilen boru sayısı.</summary>
    public int Skor { get; private set; }

    /// <summary>Dosyadan okunan / bu oturumda kırılan en yüksek skor.</summary>
    public int EnYuksekSkor { get; set; }

    /// <summary>Engellerin o anki hızı.</summary>
    public double Hiz { get; private set; } = BaslangicHizi;

    /// <summary>Son turda en yüksek skor kırıldı mı?</summary>
    public bool RekorKirildi { get; private set; }

    /// <summary>Skoru bir artırır ve gerekiyorsa hızı yükseltir.</summary>
    public void SkoruArtir()
    {
        Skor++;

        // Her HizArtisAraligi skorda bir oyun biraz hızlanır.
        if (Skor % HizArtisAraligi == 0)
        {
            Hiz = Math.Min(Hiz + 0.4, EnYuksekHiz);
        }
    }

    /// <summary>Oyun bittiğinde çağrılır; gerekirse rekoru günceller.</summary>
    /// <returns>Rekor kırıldıysa true.</returns>
    public bool OyunuBitir()
    {
        Durum = DurumTuru.Bitti;
        RekorKirildi = Skor > EnYuksekSkor;
        if (RekorKirildi)
        {
            EnYuksekSkor = Skor;
        }

        return RekorKirildi;
    }

    /// <summary>Yeni tur için skoru ve hızı sıfırlar. En yüksek skor korunur.</summary>
    public void Sifirla()
    {
        Skor = 0;
        Hiz = BaslangicHizi;
        RekorKirildi = false;
        Durum = DurumTuru.Bekliyor;
    }
}

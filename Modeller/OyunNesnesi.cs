namespace FlappyBird.Modeller;

/// <summary>
/// Oyun alanındaki tüm nesnelerin ortak atası.
/// Konum ve boyut bilgisini tutar, çarpışma için dikdörtgen üretir.
/// </summary>
public abstract class OyunNesnesi
{
    /// <summary>Nesnenin sol üst köşesinin yatay konumu.</summary>
    public double X { get; protected set; }

    /// <summary>Nesnenin sol üst köşesinin dikey konumu.</summary>
    public double Y { get; protected set; }

    /// <summary>Nesnenin genişliği (piksel).</summary>
    public int Genislik { get; protected set; }

    /// <summary>Nesnenin yüksekliği (piksel).</summary>
    public int Yukseklik { get; protected set; }

    /// <summary>Çarpışma denetiminde kullanılan dikdörtgen.</summary>
    public virtual Rectangle Sinir => new((int)Math.Round(X), (int)Math.Round(Y), Genislik, Yukseklik);

    /// <summary>Nesnenin bir oyun adımındaki davranışını uygular.</summary>
    public abstract void Guncelle();

    /// <summary>Nesneyi ekrana çizer.</summary>
    public abstract void Ciz(Graphics g);
}

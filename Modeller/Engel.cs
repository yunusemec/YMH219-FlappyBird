namespace FlappyBird.Modeller;

/// <summary>
/// Sağdan sola gelen boru çifti. Üstte ve altta birer boru, aralarında
/// kuşun geçebileceği bir boşluk bulunur.
/// </summary>
public class Engel : OyunNesnesi
{
    /// <summary>Boruların genişliği.</summary>
    public const int BoruGenisligi = 70;

    /// <summary>Boşluğun en küçük yüksekliği.</summary>
    public const int EnKucukBosluk = 150;

    private readonly Random _rastgele;
    private readonly int _alanYuksekligi;

    /// <summary>Boşluğun üst kenarının dikey konumu.</summary>
    public int BoslukUstu { get; private set; }

    /// <summary>Boşluğun yüksekliği.</summary>
    public int BoslukYuksekligi { get; private set; }

    /// <summary>Engelin yatay hareket hızı (piksel / adım).</summary>
    public double Hiz { get; set; }

    /// <summary>Kuş bu engeli geçtiyse true olur; skorun bir kez artmasını sağlar.</summary>
    public bool Gecildi { get; set; }

    /// <summary>Üstteki borunun dikdörtgeni.</summary>
    public Rectangle UstBoru => new((int)Math.Round(X), 0, BoruGenisligi, BoslukUstu);

    /// <summary>Alttaki borunun dikdörtgeni.</summary>
    public Rectangle AltBoru => new(
        (int)Math.Round(X),
        BoslukUstu + BoslukYuksekligi,
        BoruGenisligi,
        Math.Max(0, _alanYuksekligi - (BoslukUstu + BoslukYuksekligi)));

    /// <summary>Engelin tamamını kaplayan dikdörtgen.</summary>
    public override Rectangle Sinir => new((int)Math.Round(X), 0, BoruGenisligi, _alanYuksekligi);

    /// <summary>Yeni bir boru çifti oluşturur.</summary>
    /// <param name="x">Başlangıç yatay konumu.</param>
    /// <param name="alanYuksekligi">Oyun alanının yüksekliği.</param>
    /// <param name="hiz">Sola doğru hareket hızı.</param>
    /// <param name="rastgele">Boşluk konumunu belirleyen rastgele sayı üreteci.</param>
    public Engel(double x, int alanYuksekligi, double hiz, Random rastgele)
    {
        ArgumentNullException.ThrowIfNull(rastgele);

        X = x;
        Y = 0;
        Genislik = BoruGenisligi;
        Yukseklik = alanYuksekligi;
        _alanYuksekligi = alanYuksekligi;
        _rastgele = rastgele;
        Hiz = hiz;
        BoslukYuksekligi = EnKucukBosluk;
        BosluguRastgeleSec();
    }

    /// <summary>Engeli bir adım sola kaydırır.</summary>
    public override void Guncelle()
    {
        X -= Hiz;
    }

    /// <summary>Engeli ekranın sağına taşıyıp yeni bir boşlukla yeniden konumlandırır.</summary>
    /// <param name="yeniX">Engelin taşınacağı yatay konum.</param>
    public void YenidenKonumlandir(double yeniX)
    {
        X = yeniX;
        Gecildi = false;
        BosluguRastgeleSec();
    }

    /// <summary>Boşluğun yüksekliğini ve dikey konumunu rastgele belirler.</summary>
    private void BosluguRastgeleSec()
    {
        BoslukYuksekligi = _rastgele.Next(EnKucukBosluk, EnKucukBosluk + 60);

        // Boşluk, alanın üst ve alt %12'lik kısmına taşmasın.
        int enAz = (int)(_alanYuksekligi * 0.12);
        int enCok = _alanYuksekligi - BoslukYuksekligi - (int)(_alanYuksekligi * 0.12);
        if (enCok <= enAz)
        {
            enCok = enAz + 1;
        }

        BoslukUstu = _rastgele.Next(enAz, enCok);
    }

    /// <summary>Verilen dikdörtgen borulardan biriyle kesişiyor mu?</summary>
    public bool CarpistiMi(Rectangle hedef)
    {
        return hedef.IntersectsWith(UstBoru) || hedef.IntersectsWith(AltBoru);
    }

    /// <summary>Üst ve alt boruyu ağızlıklarıyla birlikte çizer.</summary>
    public override void Ciz(Graphics g)
    {
        using var govde = new SolidBrush(Color.FromArgb(76, 175, 80));
        using var koyu = new SolidBrush(Color.FromArgb(56, 142, 60));
        using var kenar = new Pen(Color.FromArgb(27, 94, 32), 2f);

        BoruCiz(g, UstBoru, govde, koyu, kenar, agizAltta: true);
        BoruCiz(g, AltBoru, govde, koyu, kenar, agizAltta: false);
    }

    /// <summary>Tek bir boruyu, ucundaki kalın ağızlıkla birlikte çizer.</summary>
    private static void BoruCiz(Graphics g, Rectangle boru, Brush govde, Brush koyu, Pen kenar, bool agizAltta)
    {
        if (boru.Height <= 0)
        {
            return;
        }

        g.FillRectangle(govde, boru);
        g.DrawRectangle(kenar, boru);

        const int agizYuksekligi = 26;
        const int tasma = 6;
        var agiz = agizAltta
            ? new Rectangle(boru.X - tasma, boru.Bottom - agizYuksekligi, boru.Width + (2 * tasma), agizYuksekligi)
            : new Rectangle(boru.X - tasma, boru.Y, boru.Width + (2 * tasma), agizYuksekligi);

        g.FillRectangle(koyu, agiz);
        g.DrawRectangle(kenar, agiz);
    }
}

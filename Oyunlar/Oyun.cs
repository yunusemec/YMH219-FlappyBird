using FlappyBird.Modeller;

namespace FlappyBird.Oyunlar;

/// <summary>
/// Oyunun beynidir: kuşu ve engelleri yönetir, her adımda konumları günceller,
/// çarpışmayı ve skoru hesaplar. Arayüzden tamamen bağımsızdır.
/// </summary>
public class Oyun
{
    /// <summary>Oyun alanındaki boru çifti sayısı.</summary>
    public const int EngelSayisi = 3;

    /// <summary>Zeminin yüksekliği.</summary>
    public const int ZeminYuksekligi = 60;

    private readonly Random _rastgele = new();
    private readonly List<Engel> _engeller = new();

    /// <summary>Oyun alanının boyutu.</summary>
    public Size Alan { get; private set; }

    /// <summary>Oyuncunun kuşu.</summary>
    public Kus Kus { get; }

    /// <summary>Oyunun sayısal durumu.</summary>
    public OyunDurumu Durum { get; } = new();

    /// <summary>Oyun alanındaki engeller.</summary>
    public IReadOnlyList<Engel> Engeller => _engeller;

    /// <summary>İki engel arasındaki yatay mesafe.</summary>
    private int EngelAraligi => Math.Max(180, Alan.Width / 2);

    /// <summary>Zeminin başladığı dikey konum.</summary>
    public int ZeminY => Alan.Height - ZeminYuksekligi;

    /// <summary>Skor arttığında tetiklenir.</summary>
    public event EventHandler? SkorArtti;

    /// <summary>Oyun bittiğinde tetiklenir.</summary>
    public event EventHandler? OyunBitti;

    /// <summary>Belirtilen alan boyutunda yeni bir oyun kurar.</summary>
    public Oyun(Size alan)
    {
        Alan = alan;
        Kus = new Kus(alan.Width * 0.25, alan.Height * 0.4);
        EngelleriKur();
    }

    /// <summary>Pencere boyutu değişirse oyun alanını günceller.</summary>
    public void AlaniDegistir(Size yeniAlan)
    {
        if (yeniAlan.Width <= 0 || yeniAlan.Height <= 0)
        {
            return;
        }

        Alan = yeniAlan;
    }

    /// <summary>Engelleri ekranın sağına, eşit aralıklarla yerleştirir.</summary>
    private void EngelleriKur()
    {
        _engeller.Clear();
        for (int i = 0; i < EngelSayisi; i++)
        {
            double x = Alan.Width + (i * EngelAraligi);
            _engeller.Add(new Engel(x, ZeminY, Durum.Hiz, _rastgele));
        }
    }

    /// <summary>Space / Up tuşunun karşılığı: bekliyorsa oyunu başlatır, oynuyorsa zıplatır.</summary>
    public void Zipla()
    {
        switch (Durum.Durum)
        {
            case DurumTuru.Bekliyor:
                Durum.Durum = DurumTuru.Oynaniyor;
                Kus.Zipla();
                break;

            case DurumTuru.Oynaniyor:
                Kus.Zipla();
                break;
        }
    }

    /// <summary>Oyunu baştan başlatır.</summary>
    public void YenidenBaslat()
    {
        Durum.Sifirla();
        Kus.BasaDon();
        EngelleriKur();
    }

    /// <summary>
    /// Bir oyun adımı. Zamanlayıcı her tetiklendiğinde çağrılır.
    /// Kuşu ve engelleri hareket ettirir, skoru ve çarpışmayı denetler.
    /// </summary>
    public void Guncelle()
    {
        if (Durum.Durum != DurumTuru.Oynaniyor)
        {
            return;
        }

        Kus.Guncelle();

        foreach (Engel engel in _engeller)
        {
            engel.Hiz = Durum.Hiz;
            engel.Guncelle();

            // Ekranın solundan tamamen çıkan engel, en sağdakinin arkasına taşınır.
            if (engel.X + Engel.BoruGenisligi < 0)
            {
                double enSag = _engeller.Max(e => e.X);
                engel.YenidenKonumlandir(enSag + EngelAraligi);
            }

            // Kuş boruyu geçtiyse skor bir artar.
            if (!engel.Gecildi && engel.X + Engel.BoruGenisligi < Kus.X)
            {
                engel.Gecildi = true;
                Durum.SkoruArtir();
                SkorArtti?.Invoke(this, EventArgs.Empty);
            }
        }

        if (CarpismaVarMi())
        {
            Durum.OyunuBitir();
            OyunBitti?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Kuş; tavana, zemine veya borulardan birine çarptı mı?
    /// Dikdörtgen kesişimi <see cref="Rectangle.IntersectsWith"/> ile kontrol edilir.
    /// </summary>
    public bool CarpismaVarMi()
    {
        Rectangle kusAlani = Kus.Sinir;

        // Tavan ve zemin
        if (kusAlani.Top <= 0 || kusAlani.Bottom >= ZeminY)
        {
            return true;
        }

        // Borular
        return _engeller.Any(engel => engel.CarpistiMi(kusAlani));
    }
}

using System.Drawing.Drawing2D;

namespace FlappyBird.Modeller;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Her adımda yer çekimiyle aşağı düşer,
/// <see cref="Zipla"/> çağrıldığında yukarı doğru hız kazanır.
/// </summary>
public class Kus : OyunNesnesi
{
    /// <summary>Her adımda dikey hıza eklenen yer çekimi ivmesi.</summary>
    public const double YerCekimi = 0.55;

    /// <summary>Zıplama anında dikey hıza verilen değer (yukarı yön negatiftir).</summary>
    public const double ZiplamaGucu = -8.5;

    /// <summary>Düşme hızının üst sınırı; kuşun kontrolsüz hızlanmasını engeller.</summary>
    public const double EnYuksekDusmeHizi = 12.0;

    private readonly double _baslangicY;

    /// <summary>Kuşun o anki dikey hızı. Negatifse yukarı, pozitifse aşağı gidiyor demektir.</summary>
    public double DikeyHiz { get; private set; }

    /// <summary>Çizimde kullanılan eğim açısı (dereceye çevrilmiş hız).</summary>
    public float Egim => (float)Math.Clamp(DikeyHiz * 3.0, -25.0, 70.0);

    /// <summary>Yeni bir kuş oluşturur.</summary>
    /// <param name="x">Kuşun sabit yatay konumu.</param>
    /// <param name="y">Başlangıç dikey konumu.</param>
    /// <param name="boyut">Kuşun kare kenar uzunluğu.</param>
    public Kus(double x, double y, int boyut = 30)
    {
        X = x;
        Y = y;
        _baslangicY = y;
        Genislik = boyut;
        Yukseklik = boyut;
    }

    /// <summary>Bir oyun adımı: hıza yer çekimi eklenir, konum hıza göre güncellenir.</summary>
    public override void Guncelle()
    {
        DikeyHiz = Math.Min(DikeyHiz + YerCekimi, EnYuksekDusmeHizi);
        Y += DikeyHiz;
    }

    /// <summary>Kuşa yukarı doğru hız vererek zıplatır.</summary>
    public void Zipla()
    {
        DikeyHiz = ZiplamaGucu;
    }

    /// <summary>Kuşu başlangıç konumuna ve sıfır hıza döndürür.</summary>
    public void BasaDon()
    {
        Y = _baslangicY;
        DikeyHiz = 0;
    }

    /// <summary>Kuşu gövde, kanat, göz ve gaga olarak çizer.</summary>
    public override void Ciz(Graphics g)
    {
        Rectangle alan = Sinir;

        // Kuşun hızına göre hafifçe eğilmesi
        GraphicsState durum = g.Save();
        g.TranslateTransform(alan.X + (alan.Width / 2f), alan.Y + (alan.Height / 2f));
        g.RotateTransform(Egim);
        g.TranslateTransform(-(alan.X + (alan.Width / 2f)), -(alan.Y + (alan.Height / 2f)));

        using (var govde = new SolidBrush(Color.FromArgb(252, 211, 77)))
        using (var kenar = new Pen(Color.FromArgb(146, 100, 10), 2f))
        using (var kanat = new SolidBrush(Color.FromArgb(245, 158, 11)))
        using (var gaga = new SolidBrush(Color.FromArgb(234, 88, 12)))
        using (var akGoz = new SolidBrush(Color.White))
        using (var karaGoz = new SolidBrush(Color.FromArgb(31, 41, 55)))
        {
            g.FillEllipse(govde, alan);
            g.DrawEllipse(kenar, alan);
            g.FillEllipse(kanat, alan.X + 3, alan.Y + (alan.Height / 2) - 2, alan.Width / 2, alan.Height / 3);
            g.FillPolygon(gaga, new[]
            {
                new Point(alan.Right - 2, alan.Y + (alan.Height / 2) - 4),
                new Point(alan.Right + 9, alan.Y + (alan.Height / 2)),
                new Point(alan.Right - 2, alan.Y + (alan.Height / 2) + 4)
            });
            g.FillEllipse(akGoz, alan.Right - 13, alan.Y + 6, 9, 9);
            g.FillEllipse(karaGoz, alan.Right - 10, alan.Y + 8, 5, 5);
        }

        g.Restore(durum);
    }
}

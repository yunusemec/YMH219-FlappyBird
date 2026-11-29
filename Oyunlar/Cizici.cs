using System.Drawing.Drawing2D;
using FlappyBird.Modeller;

namespace FlappyBird.Oyunlar;

/// <summary>
/// Oyunun ekrana çizilmesinden sorumlu sınıf. Oyun mantığı içermez;
/// yalnızca verilen <see cref="Oyun"/> nesnesinin o anki hâlini resmeder.
/// </summary>
public class Cizici : IDisposable
{
    private readonly Font _skorYazisi = new("Segoe UI", 26F, FontStyle.Bold);
    private readonly Font _baslikYazisi = new("Segoe UI", 30F, FontStyle.Bold);
    private readonly Font _bilgiYazisi = new("Segoe UI", 13F, FontStyle.Regular);
    private readonly Font _kucukYazi = new("Segoe UI", 11F, FontStyle.Regular);
    private readonly StringFormat _ortala = new()
    {
        Alignment = StringAlignment.Center,
        LineAlignment = StringAlignment.Center
    };

    private bool _atildi;

    /// <summary>Oyunun tamamını çizer.</summary>
    public void Ciz(Graphics g, Oyun oyun)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(oyun);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        GokyuzuCiz(g, oyun.Alan);

        foreach (Engel engel in oyun.Engeller)
        {
            engel.Ciz(g);
        }

        ZeminCiz(g, oyun);
        oyun.Kus.Ciz(g);
        SkorCiz(g, oyun);
        KaplamaCiz(g, oyun);
    }

    /// <summary>Gökyüzü degradesini ve bulutları çizer.</summary>
    private static void GokyuzuCiz(Graphics g, Size alan)
    {
        using var firca = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(1, alan.Width), Math.Max(1, alan.Height)),
            Color.FromArgb(129, 212, 250),
            Color.FromArgb(225, 245, 254),
            LinearGradientMode.Vertical);
        g.FillRectangle(firca, 0, 0, alan.Width, alan.Height);

        using var bulut = new SolidBrush(Color.FromArgb(120, 255, 255, 255));
        BulutCiz(g, bulut, 60, 90, 70);
        BulutCiz(g, bulut, 300, 150, 90);
        BulutCiz(g, bulut, 180, 260, 60);
    }

    private static void BulutCiz(Graphics g, Brush firca, int x, int y, int genislik)
    {
        int h = genislik / 2;
        g.FillEllipse(firca, x, y, genislik, h);
        g.FillEllipse(firca, x + (genislik / 4), y - (h / 3), genislik / 2, h);
        g.FillEllipse(firca, x + (genislik / 2), y, genislik / 2, h);
    }

    /// <summary>Zemini ve üzerindeki çim şeridini çizer.</summary>
    private static void ZeminCiz(Graphics g, Oyun oyun)
    {
        var zemin = new Rectangle(0, oyun.ZeminY, oyun.Alan.Width, Oyun.ZeminYuksekligi);
        using var toprak = new SolidBrush(Color.FromArgb(222, 184, 135));
        using var cim = new SolidBrush(Color.FromArgb(124, 179, 66));
        using var cizgi = new Pen(Color.FromArgb(85, 139, 47), 2f);

        g.FillRectangle(toprak, zemin);
        g.FillRectangle(cim, 0, oyun.ZeminY, oyun.Alan.Width, 14);
        g.DrawLine(cizgi, 0, oyun.ZeminY, oyun.Alan.Width, oyun.ZeminY);
    }

    /// <summary>Sol üstte skoru, sağ üstte en yüksek skoru yazar.</summary>
    private void SkorCiz(Graphics g, Oyun oyun)
    {
        using var beyaz = new SolidBrush(Color.White);
        using var golge = new SolidBrush(Color.FromArgb(120, 0, 0, 0));

        string skor = oyun.Durum.Skor.ToString();
        g.DrawString(skor, _skorYazisi, golge, 22, 18);
        g.DrawString(skor, _skorYazisi, beyaz, 20, 16);

        string rekor = $"Rekor: {oyun.Durum.EnYuksekSkor}";
        SizeF olcu = g.MeasureString(rekor, _kucukYazi);
        using var koyu = new SolidBrush(Color.FromArgb(55, 71, 79));
        g.DrawString(rekor, _kucukYazi, koyu, oyun.Alan.Width - olcu.Width - 16, 20);
    }

    /// <summary>Başlangıç ve Game Over ekranlarını çizer.</summary>
    private void KaplamaCiz(Graphics g, Oyun oyun)
    {
        if (oyun.Durum.Durum == DurumTuru.Oynaniyor)
        {
            return;
        }

        var kutu = new Rectangle(
            (int)(oyun.Alan.Width * 0.08),
            (int)(oyun.Alan.Height * 0.28),
            (int)(oyun.Alan.Width * 0.84),
            (int)(oyun.Alan.Height * 0.34));

        using var perde = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
        using var arka = new SolidBrush(Color.FromArgb(245, 255, 255, 255));
        using var kenar = new Pen(Color.FromArgb(55, 71, 79), 2f);
        using var koyu = new SolidBrush(Color.FromArgb(38, 50, 56));
        using var kirmizi = new SolidBrush(Color.FromArgb(198, 40, 40));
        using var yesil = new SolidBrush(Color.FromArgb(46, 125, 50));

        g.FillRectangle(perde, 0, 0, oyun.Alan.Width, oyun.Alan.Height);
        g.FillRectangle(arka, kutu);
        g.DrawRectangle(kenar, kutu);

        var ustSatir = new RectangleF(kutu.X, kutu.Y + 18, kutu.Width, 50);
        var ortaSatir = new RectangleF(kutu.X, kutu.Y + 78, kutu.Width, 34);
        var altSatir = new RectangleF(kutu.X, kutu.Bottom - 56, kutu.Width, 34);

        if (oyun.Durum.Durum == DurumTuru.Bekliyor)
        {
            g.DrawString("FLAPPY BIRD", _baslikYazisi, koyu, ustSatir, _ortala);
            g.DrawString("Başlamak için SPACE", _bilgiYazisi, yesil, ortaSatir, _ortala);
            g.DrawString("Zıplamak için SPACE veya YUKARI OK", _kucukYazi, koyu, altSatir, _ortala);
            return;
        }

        g.DrawString("GAME OVER", _baslikYazisi, kirmizi, ustSatir, _ortala);
        g.DrawString($"Skor: {oyun.Durum.Skor}    Rekor: {oyun.Durum.EnYuksekSkor}", _bilgiYazisi, koyu, ortaSatir, _ortala);

        var rekorSatiri = new RectangleF(kutu.X, kutu.Y + 112, kutu.Width, 28);
        if (oyun.Durum.RekorKirildi)
        {
            g.DrawString("Yeni rekor!", _bilgiYazisi, yesil, rekorSatiri, _ortala);
        }

        g.DrawString("Yeniden başlamak için R veya Yeni Oyun", _kucukYazi, koyu, altSatir, _ortala);
    }

    /// <summary>Yazı tiplerini serbest bırakır.</summary>
    public void Dispose()
    {
        if (_atildi)
        {
            return;
        }

        _skorYazisi.Dispose();
        _baslikYazisi.Dispose();
        _bilgiYazisi.Dispose();
        _kucukYazi.Dispose();
        _ortala.Dispose();
        _atildi = true;
        GC.SuppressFinalize(this);
    }
}

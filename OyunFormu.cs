using FlappyBird.Oyunlar;
using FlappyBird.Servisler;

namespace FlappyBird;

/// <summary>
/// Oyunun penceresi. Yalnızca çizim yüzeyini, zamanlayıcıyı ve klavye/düğme
/// olaylarını yönetir; oyun kuralları <see cref="Oyun"/> sınıfındadır.
/// </summary>
public partial class OyunFormu : Form
{
    private readonly Cizici _cizici = new();
    private readonly SkorDeposu _skorDeposu = new();
    private readonly Oyun _oyun;

    public OyunFormu()
    {
        InitializeComponent();
        _oyun = new Oyun(oyunAlani.ClientSize);

        // Önceki oturumlardan kalan rekoru yükle.
        _oyun.Durum.EnYuksekSkor = _skorDeposu.Oku();

        OlaylariBagla();
        DugmeyiYerlestir();
        DurumuYansit();
        oyunZamanlayicisi.Start();
    }

    /// <summary>Denetim ve oyun olaylarını bağlar.</summary>
    private void OlaylariBagla()
    {
        oyunAlani.Paint += OyunAlani_Paint;
        oyunAlani.Resize += OyunAlani_Resize;
        oyunZamanlayicisi.Tick += OyunZamanlayicisi_Tick;
        btnYeniOyun.Click += BtnYeniOyun_Click;
        KeyDown += OyunFormu_KeyDown;

        _oyun.SkorArtti += (_, _) => DurumuYansit();
        _oyun.OyunBitti += Oyun_OyunBitti;
    }

    // ----------------------- Oyun döngüsü -----------------------

    /// <summary>Zamanlayıcının her tetiklenişinde oyun bir adım ilerler.</summary>
    private void OyunZamanlayicisi_Tick(object? sender, EventArgs e)
    {
        _oyun.Guncelle();
        oyunAlani.Invalidate();
    }

    /// <summary>Paneli çizmek için çiziciye devreder.</summary>
    private void OyunAlani_Paint(object? sender, PaintEventArgs e)
    {
        _cizici.Ciz(e.Graphics, _oyun);
    }

    /// <summary>Panel yeniden boyutlanırsa oyun alanı ve düğme konumu güncellenir.</summary>
    private void OyunAlani_Resize(object? sender, EventArgs e)
    {
        _oyun.AlaniDegistir(oyunAlani.ClientSize);
        DugmeyiYerlestir();
    }

    /// <summary>"Yeni Oyun" düğmesini oyun alanının sağ alt köşesine yerleştirir.</summary>
    private void DugmeyiYerlestir()
    {
        btnYeniOyun.Location = new Point(
            Math.Max(8, oyunAlani.ClientSize.Width - btnYeniOyun.Width - 14),
            Math.Max(8, oyunAlani.ClientSize.Height - btnYeniOyun.Height - 14));
    }

    // ----------------------- Kullanıcı girdisi -----------------------

    /// <summary>Space / Yukarı ok zıplatır, R yeniden başlatır.</summary>
    private void OyunFormu_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
                e.Handled = true;
                e.SuppressKeyPress = true;
                _oyun.Zipla();
                DurumuYansit();
                break;

            case Keys.R:
                e.Handled = true;
                YeniOyun();
                break;
        }
    }

    private void BtnYeniOyun_Click(object? sender, EventArgs e)
    {
        YeniOyun();
        oyunAlani.Focus();
    }

    /// <summary>Oyunu baştan başlatır.</summary>
    private void YeniOyun()
    {
        _oyun.YenidenBaslat();
        DurumuYansit();
        oyunAlani.Invalidate();
    }

    // ----------------------- Durum göstergesi -----------------------

    /// <summary>Oyun bittiğinde rekor kırıldıysa dosyaya yazılır.</summary>
    private void Oyun_OyunBitti(object? sender, EventArgs e)
    {
        if (_oyun.Durum.RekorKirildi && !_skorDeposu.Yaz(_oyun.Durum.EnYuksekSkor))
        {
            // Rekor kaydedilemese bile oyun devam eder; kullanıcı durum şeridinden görür.
            durumEtiketi.Text = _skorDeposu.SonHata ?? "Rekor kaydedilemedi.";
            durumEtiketi.ForeColor = Color.FromArgb(183, 28, 28);
            return;
        }

        DurumuYansit();
    }

    /// <summary>Durum şeridini oyunun güncel durumuna göre tazeler.</summary>
    private void DurumuYansit()
    {
        skorEtiketi.Text = $"Skor: {_oyun.Durum.Skor}";
        rekorEtiketi.Text = $"Rekor: {_oyun.Durum.EnYuksekSkor}";

        switch (_oyun.Durum.Durum)
        {
            case DurumTuru.Bekliyor:
                durumEtiketi.Text = "Hazır — başlamak için SPACE tuşuna basın.";
                durumEtiketi.ForeColor = Color.FromArgb(21, 101, 192);
                break;

            case DurumTuru.Oynaniyor:
                durumEtiketi.Text = "Oyun devam ediyor — SPACE ile zıpla.";
                durumEtiketi.ForeColor = Color.FromArgb(27, 94, 32);
                break;

            case DurumTuru.Bitti:
                durumEtiketi.Text = _oyun.Durum.RekorKirildi
                    ? $"GAME OVER — yeni rekor: {_oyun.Durum.Skor}! R ile yeniden başla."
                    : $"GAME OVER — skorunuz {_oyun.Durum.Skor}. R ile yeniden başla.";
                durumEtiketi.ForeColor = Color.FromArgb(183, 28, 28);
                break;
        }
    }
}

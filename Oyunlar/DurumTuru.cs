namespace FlappyBird.Oyunlar;

/// <summary>Oyunun içinde bulunduğu aşama.</summary>
public enum DurumTuru
{
    /// <summary>Oyun başlamadı, kullanıcı Space tuşunu bekliyor.</summary>
    Bekliyor,

    /// <summary>Oyun devam ediyor.</summary>
    Oynaniyor,

    /// <summary>Oyun bitti, Game Over ekranı gösteriliyor.</summary>
    Bitti
}

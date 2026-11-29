namespace FlappyBird.Denetimler;

/// <summary>
/// Oyunun çizildiği panel. Standart <see cref="Panel"/> çift tamponlu olmadığı
/// için titreme oluşur; bu sınıf çift tamponlamayı açarak bunu önler.
/// </summary>
public class CizimPaneli : Panel
{
    public CizimPaneli()
    {
        DoubleBuffered = true;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer,
            true);
    }
}

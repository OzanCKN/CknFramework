namespace Ckn.Framework.Level.Managers;
/// <summary>
/// Oyun seviyelerinin yüklenmesi, yeniden başlatılması ve sonraki seviyeye geçiş işlemlerini yöneten sınıf.
/// </summary>
public class LevelManager : ILevelManager
{
    /// <summary>
    /// Belirtilen seviyeyi yükler.
    /// </summary>
    /// <param name="levelName">Yüklenecek seviye adı</param>
    public void LoadLevel(string levelName)
    {
        // Seviye yükleme kodu
    }

    /// <summary>
    /// Mevcut seviyeyi yeniden başlatır.
    /// </summary>
    public void RestartLevel()
    {
        // Seviye yeniden başlatma kodu
    }

    /// <summary>
    /// Sonraki seviyeye geçiş yapar.
    /// </summary>
    public void NextLevel()
    {
        // Sonraki seviyeye geçiş kodu
    }
}
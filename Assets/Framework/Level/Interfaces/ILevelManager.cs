namespace Ckn.Framework.Level.Interfaces;
/// <summary>
/// Seviye yönetimi işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface ILevelManager
{
    /// <summary>
    /// Belirtilen seviyeyi yükler.
    /// </summary>
    void LoadLevel(string levelName);

    /// <summary>
    /// Mevcut seviyeyi yeniden başlatır.
    /// </summary>
    void RestartLevel();

    /// <summary>
    /// Sonraki seviyeye geçiş yapar.
    /// </summary>
    void NextLevel();
}
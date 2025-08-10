namespace Ckn.Framework.Audio.Interfaces;
/// <summary>
/// Oyun içi ses yönetimi işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface IAudioManager
{
    /// <summary>
    /// Belirtilen ses efektini oynatır.
    /// </summary>
    void PlaySound(string soundName);

    /// <summary>
    /// Belirtilen müziği oynatır.
    /// </summary>
    void PlayMusic(string musicName);

    /// <summary>
    /// Ses seviyesini ayarlar.
    /// </summary>
    void SetVolume(float volume);

    /// <summary>
    /// Tüm sesleri sessize alır veya açar.
    /// </summary>
    void Mute(bool mute);
}
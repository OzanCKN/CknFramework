using Ckn.Framework.Audio.Interfaces;

namespace Ckn.Framework.Audio.Managers;
/// <summary>
/// Oyun içi ses efektleri ve müzik yönetimi işlemlerini yöneten sınıf.
/// </summary>
public class AudioManager : IAudioManager
{
    /// <summary>
    /// Belirtilen ses efektini oynatır.
    /// </summary>
    public void PlaySound(string soundName)
    {
        // Ses efekti oynatma kodu
    }

    /// <summary>
    /// Belirtilen müziği oynatır.
    /// </summary>
    public void PlayMusic(string musicName)
    {
        // Müzik oynatma kodu
    }

    /// <summary>
    /// Ses seviyesini ayarlar.
    /// </summary>
    public void SetVolume(float volume)
    {
        // Ses seviyesi ayarlama kodu
    }

    /// <summary>
    /// Tüm sesleri sessize alır veya açar.
    /// </summary>
    public void Mute(bool mute)
    {
        // Sessiz mod kodu
    }
}
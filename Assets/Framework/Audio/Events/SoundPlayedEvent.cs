namespace Ckn.Framework.Audio.Events;
/// <summary>
/// Bir ses efektinin oynatıldığını bildiren event veri sınıfı.
/// </summary>
public class SoundPlayedEvent
{
    /// <summary>
    /// Oynatılan sesin adı.
    /// </summary>
    public string SoundName { get; }
    public SoundPlayedEvent(string soundName) => SoundName = soundName;
}

//EventBus.Publish(new SoundPlayedEvent("Jump"));
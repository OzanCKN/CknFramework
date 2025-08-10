namespace Ckn.Framework.Player.Events;
/// <summary>
/// Oyuncunun öldüğünü bildiren event veri sınıfı.
/// </summary>
public class PlayerDiedEvent
{
    /// <summary>
    /// Ölen oyuncunun kimliği.
    /// </summary>
    public int PlayerId { get; }
    public PlayerDiedEvent(int playerId) => PlayerId = playerId;
}
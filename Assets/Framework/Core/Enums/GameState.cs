namespace Ckn.Framework.Core.Enums;
/// <summary>
/// Oyun akışındaki temel durumları tanımlar.
/// </summary>
public enum GameState
{
    /// <summary>
    /// Ana menü durumu.
    /// </summary>
    Menu,
    /// <summary>
    /// Oyun oynanıyor durumu.
    /// </summary>
    Playing,
    /// <summary>
    /// Oyun duraklatıldı durumu.
    /// </summary>
    Paused,
    /// <summary>
    /// Oyun bitti durumu.
    /// </summary>
    GameOver
}
namespace Ckn.Framework.Core.Services;
using Ckn.Framework.Core.Enums;

/// <summary>
/// Oyun akışını ve durum geçişlerini yöneten servis.
/// </summary>
public class GameFlowManager : IService
{
    /// <summary>
    /// Mevcut oyun durumu.
    /// </summary>
    public GameState CurrentState { get; private set; }

    /// <summary>
    /// Servisi başlatır ve başlangıç durumunu ayarlar.
    /// </summary>
    public void Initialize()
    {
        CurrentState = GameState.Menu;
    }

    /// <summary>
    /// Oyun durumunu değiştirir.
    /// </summary>
    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        // Event tetiklenebilir
    }

    /// <summary>
    /// Servisi kapatır.
    /// </summary>
    public void Shutdown()
    {
        // Temizlik işlemleri
    }
}
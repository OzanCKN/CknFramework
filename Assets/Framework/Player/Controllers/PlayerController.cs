using Ckn.Framework.Core.Events;
using Ckn.Framework.Player.Data;
using Ckn.Framework.Player.Events;
using Ckn.Framework.Player.Interfaces;

namespace Ckn.Framework.Player.Controllers;
/// <summary>
/// Oyuncu hareketleri, zıplama ve hasar alma gibi temel davranışları yöneten controller sınıfı.
/// </summary>
public class PlayerController : IPlayerController
{
    private PlayerData _data;

    /// <summary>
    /// PlayerController örneği oluşturur.
    /// </summary>
    /// <param name="data">Oyuncu verisi</param>
    public PlayerController(PlayerData data)
    {
        _data = data;
    }

    /// <summary>
    /// Oyuncunun hareket etmesini sağlar.
    /// </summary>
    public void Move(float horizontal, float vertical)
    {
        // Hareket kodu
    }

    /// <summary>
    /// Oyuncunun zıplamasını sağlar.
    /// </summary>
    public void Jump()
    {
        // Zıplama kodu
    }

    /// <summary>
    /// Oyuncunun hasar almasını ve ölmesini yönetir.
    /// </summary>
    public void TakeDamage(int amount)
    {
        _data.Health -= amount;
        if (_data.Health <= 0)
        {
            EventBus.Publish(new PlayerDiedEvent(_data.Id));
        }
    }
}
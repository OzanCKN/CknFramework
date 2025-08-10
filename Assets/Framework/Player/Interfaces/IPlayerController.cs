namespace Ckn.Framework.Player.Interfaces;
/// <summary>
/// Oyuncu kontrol işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface IPlayerController
{
    /// <summary>
    /// Oyuncunun hareket etmesini sağlar.
    /// </summary>
    void Move(float horizontal, float vertical);

    /// <summary>
    /// Oyuncunun zıplamasını sağlar.
    /// </summary>
    void Jump();

    /// <summary>
    /// Oyuncunun hasar almasını ve ölmesini yönetir.
    /// </summary>
    void TakeDamage(int amount);
}
namespace Ckn.Framework.AI.Interfaces;
/// <summary>
/// Yapay zeka ajanlarının yönetimini sağlayan temel arayüz.
/// </summary>
public interface IAIManager
{
    /// <summary>
    /// Tüm ajanların AI güncellemesini gerçekleştirir.
    /// </summary>
    void UpdateAI();

    /// <summary>
    /// Yeni bir ajanı kaydeder.
    /// </summary>
    void RegisterAgent(IAgent agent);

    /// <summary>
    /// Bir ajanı kayıttan çıkarır.
    /// </summary>
    void UnregisterAgent(IAgent agent);
}
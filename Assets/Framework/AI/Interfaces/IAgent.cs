namespace Ckn.Framework.AI.Interfaces;
/// <summary>
/// Bir yapay zeka ajanı için temel arayüz.
/// Ajanın hareket ve hedef belirleme davranışlarını tanımlar.
/// </summary>
public interface IAgent
{
    /// <summary>
    /// Ajanın bir turda gerçekleştireceği eylemi tanımlar.
    /// </summary>
    void Act();

    /// <summary>
    /// Ajanın hedef pozisyonunu ayarlar.
    /// </summary>
    void SetTarget(Vector3 target);
}
namespace Ckn.Framework.Player.Data;
/// <summary>
/// Oyuncu ile ilgili temel verileri tutan veri sınıfı.
/// Can, skor ve ileride envanter gibi bilgileri içerir.
/// </summary>
public class PlayerData
{
    /// <summary>
    /// Oyuncunun mevcut Id değeri.
    /// </summary>
    public int Id { get; internal set; }
    /// <summary>
    /// Oyuncunun mevcut can değeri.
    /// </summary>
    public int Health { get; set; }

    /// <summary>
    /// Oyuncunun mevcut skor değeri.
    /// </summary>
    public int Score { get; set; }

    // Envanter, yetenekler vb. eklenebilir
}
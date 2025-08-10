namespace Ckn.Framework.Economy.Events;
/// <summary>
/// Para biriminde değişiklik olduğunda tetiklenen event veri sınıfı.
/// </summary>
public class CurrencyChangedEvent
{
    /// <summary>
    /// Değişen para biriminin tipi.
    /// </summary>
    public string Type { get; }

    /// <summary>
    /// Güncel miktar.
    /// </summary>
    public int Amount { get; }

    /// <summary>
    /// CurrencyChangedEvent örneği oluşturur.
    /// </summary>
    /// <param name="type">Para birimi tipi</param>
    /// <param name="amount">Güncel miktar</param>
    public CurrencyChangedEvent(string type, int amount)
    {
        Type = type;
        Amount = amount;
    }
}
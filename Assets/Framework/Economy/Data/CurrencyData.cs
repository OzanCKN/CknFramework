namespace Ckn.Framework.Economy.Data;
/// <summary>
/// Oyun içi para birimi tipini ve miktarını tutan veri sınıfı.
/// </summary>
public class CurrencyData
{
    /// <summary>
    /// Para biriminin tipi (ör. Gold, Gem).
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// Para biriminin miktarı.
    /// </summary>
    public int Amount { get; set; }
}
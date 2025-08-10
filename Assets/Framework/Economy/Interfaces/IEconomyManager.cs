namespace Ckn.Framework.Economy.Interfaces;
/// <summary>
/// Oyun içi ekonomi işlemlerini yöneten temel arayüz.
/// Para birimi sorgulama, ekleme ve harcama işlemlerini tanımlar.
/// </summary>
public interface IEconomyManager
{
    /// <summary>
    /// Belirtilen para biriminin miktarını döndürür.
    /// </summary>
    int GetCurrency(string type);

    /// <summary>
    /// Belirtilen para birimine miktar ekler.
    /// </summary>
    void AddCurrency(string type, int amount);

    /// <summary>
    /// Belirtilen miktarda para harcar.
    /// </summary>
    bool SpendCurrency(string type, int amount);
}
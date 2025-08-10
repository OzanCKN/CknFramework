using Ckn.Framework.Core.Events;
using Ckn.Framework.Economy.Events;
using Ckn.Framework.Economy.Interfaces;

namespace Ckn.Framework.Economy.Managers;
/// <summary>
/// Oyun içi para birimi yönetimi, ekleme, harcama ve güncelleme işlemlerini yöneten sınıf.
/// </summary>
public class EconomyManager : IEconomyManager
{
    private Dictionary<string, int> _currencies = new();

    /// <summary>
    /// Belirtilen para biriminin miktarını döndürür.
    /// </summary>
    public int GetCurrency(string type) => _currencies.TryGetValue(type, out var amount) ? amount : 0;

    /// <summary>
    /// Belirtilen para birimine miktar ekler ve event yayınlar.
    /// </summary>
    public void AddCurrency(string type, int amount)
    {
        if (_currencies.ContainsKey(type))
            _currencies[type] += amount;
        else
            _currencies[type] = amount;
        EventBus.Publish(new CurrencyChangedEvent(type, _currencies[type]));
    }

    /// <summary>
    /// Belirtilen miktarda para harcar ve event yayınlar.
    /// </summary>
    public bool SpendCurrency(string type, int amount)
    {
        if (GetCurrency(type) >= amount)
        {
            _currencies[type] -= amount;
            EventBus.Publish(new CurrencyChangedEvent(type, _currencies[type]));
            return true;
        }
        return false;
    }
}
using System.Collections.Generic;
using Ckn.Framework.Core.Events;
using Ckn.Framework.SaveLoad.Events;
using Ckn.Framework.SaveLoad.Interfaces;
namespace Ckn.Framework.SaveLoad.Managers;

/// <summary>
/// Oyun verisinin kaydedilmesi, yüklenmesi ve silinmesi işlemlerini yöneten sınıf.
/// </summary>
public class SaveLoadManager : ISaveLoadManager
{
    private Dictionary<string, object> _storage = new();

    /// <summary>
    /// Belirtilen anahtar ile veriyi kaydeder ve event yayınlar.
    /// </summary>
    public void Save(string key, object data)
    {
        _storage[key] = data;
        EventBus.Publish(new DataSavedEvent(key));
    }

    /// <summary>
    /// Belirtilen anahtar ile veriyi yükler.
    /// </summary>
    public T Load<T>(string key)
    {
        return _storage.TryGetValue(key, out var data) ? (T)data : default;
    }

    /// <summary>
    /// Belirtilen anahtar ile veriyi siler ve event yayınlar.
    /// </summary>
    public void Delete(string key)
    {
        if (_storage.ContainsKey(key))
        {
            _storage.Remove(key);
            EventBus.Publish(new DataDeletedEvent(key));
        }
    }
}
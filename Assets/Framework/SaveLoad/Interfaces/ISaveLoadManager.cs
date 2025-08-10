namespace Ckn.Framework.SaveLoad.Interfaces;
/// <summary>
/// Oyun verisinin kaydedilmesi, yüklenmesi ve silinmesi işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface ISaveLoadManager
{
    /// <summary>
    /// Veriyi kaydeder.
    /// </summary>
    void Save(string key, object data);

    /// <summary>
    /// Veriyi yükler.
    /// </summary>
    T Load<T>(string key);

    /// <summary>
    /// Veriyi siler.
    /// </summary>
    void Delete(string key);
}
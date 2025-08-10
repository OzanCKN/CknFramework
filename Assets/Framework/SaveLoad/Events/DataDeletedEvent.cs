namespace Ckn.Framework.SaveLoad.Events;
/// <summary>
/// Bir verinin silindiğini bildiren event veri sınıfı.
/// </summary>
public class DataDeletedEvent
{
    /// <summary>
    /// Silinen verinin anahtarı.
    /// </summary>
    public string Key { get; }
    public DataDeletedEvent(string key) => Key = key;
}
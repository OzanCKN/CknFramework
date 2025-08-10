namespace Ckn.Framework.SaveLoad.Events;
/// <summary>
/// Bir verinin kaydedildiğini bildiren event veri sınıfı.
/// </summary>
public class DataSavedEvent
{
    /// <summary>
    /// Kaydedilen verinin anahtarı.
    /// </summary>
    public string Key { get; }
    public DataSavedEvent(string key) => Key = key;
}
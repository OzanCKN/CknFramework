namespace Ckn.Framework.Core.Interfaces;
/// <summary>
/// Loglama işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface ILoggerService : IService
{
    /// <summary>
    /// Bilgi mesajı loglar.
    /// </summary>
    void Log(string message);

    /// <summary>
    /// Uyarı mesajı loglar.
    /// </summary>
    void LogWarning(string message);

    /// <summary>
    /// Hata mesajı loglar.
    /// </summary>
    void LogError(string message);
}
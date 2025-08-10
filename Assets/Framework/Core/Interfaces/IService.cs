namespace Ckn.Framework.Core.Interfaces;
/// <summary>
/// Tüm servisler için temel arayüz.
/// Servislerin başlatılması ve kapatılması işlemlerini tanımlar.
/// </summary>
public interface IService
{
    /// <summary>
    /// Servisi başlatır.
    /// </summary>
    void Initialize();

    /// <summary>
    /// Servisi kapatır ve temizler.
    /// </summary>
    void Shutdown();
}
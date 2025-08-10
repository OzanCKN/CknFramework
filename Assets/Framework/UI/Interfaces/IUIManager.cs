namespace Ckn.Framework.UI.Interfaces;
/// <summary>
/// Oyun arayüzü işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface IUIManager
{
    /// <summary>
    /// Belirtilen menüyü gösterir.
    /// </summary>
    void ShowMenu(string menuName);

    /// <summary>
    /// HUD'u gösterir.
    /// </summary>
    void ShowHUD();

    /// <summary>
    /// Popup mesajı gösterir.
    /// </summary>
    void ShowPopup(string message);

    /// <summary>
    /// Para birimi bilgisini arayüzde günceller.
    /// </summary>
    void UpdateCurrency(string type, int amount);
}
using Ckn.Framework.UI.Interfaces;

namespace Ckn.Framework.UI.Managers;
/// <summary>
/// Oyun arayüzü yönetimi, menü, HUD ve popup işlemlerini yöneten sınıf.
/// </summary>
public class UIManager : IUIManager
{
    /// <summary>
    /// Belirtilen menüyü gösterir.
    /// </summary>
    public void ShowMenu(string menuName)
    {
        // Menü açma kodu
    }

    /// <summary>
    /// HUD'u gösterir.
    /// </summary>
    public void ShowHUD()
    {
        // HUD gösterme kodu
    }

    /// <summary>
    /// Popup mesajı gösterir.
    /// </summary>
    public void ShowPopup(string message)
    {
        // Popup gösterme kodu
    }

    /// <summary>
    /// Para birimi bilgisini arayüzde günceller.
    /// </summary>
    public void UpdateCurrency(string type, int amount)
    {
        // Para birimi güncelleme kodu
    }
}

//EventBus.Subscribe<CurrencyChangedEvent>(evt =>
//{
//    var uiManager = ServiceLocator.Get<IUIManager>();
//    uiManager.UpdateCurrency(evt.Type, evt.Amount);
//});
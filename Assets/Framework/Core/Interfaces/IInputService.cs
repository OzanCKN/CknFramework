namespace Ckn.Framework.Core.Interfaces;
/// <summary>
/// Oyun içi input işlemlerini tanımlayan temel arayüz.
/// </summary>
public interface IInputService
{
    /// <summary>
    /// Belirtilen eksenin değerini döndürür.
    /// </summary>
    float GetAxis(string axisName);

    /// <summary>
    /// Belirtilen butonun basılı olup olmadığını döndürür.
    /// </summary>
    bool GetButton(string buttonName);
}
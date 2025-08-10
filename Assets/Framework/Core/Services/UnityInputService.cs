namespace Ckn.Framework.Services;
/// <summary>
/// Unity'nin Input API'sini kullanan giriş servisi.
/// Oyun içi input işlemlerini soyutlar ve diğer modüllere sağlar.
/// </summary>
public class UnityInputService : IInputService
{
    /// <inheritdoc/>
    public void Initialize() { }

    /// <inheritdoc/>
    public void Shutdown() { }

    /// <summary>
    /// Belirtilen eksenin değerini döndürür.
    /// </summary>
    /// <param name="axisName">Input eksen adı</param>
    /// <returns>Eksendeki değer</returns>
    public float GetAxis(string axisName) => UnityEngine.Input.GetAxis(axisName);

    /// <summary>
    /// Belirtilen butonun basılı olup olmadığını döndürür.
    /// </summary>
    /// <param name="buttonName">Input buton adı</param>
    /// <returns>Butonun basılı olup olmadığı</returns>
    public bool GetButton(string buttonName) => UnityEngine.Input.GetButton(buttonName);
}
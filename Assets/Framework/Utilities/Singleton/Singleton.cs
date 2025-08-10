namespace Ckn.Framework.Utilities.Singleton;
/// <summary>
/// Tüm singleton sınıflar için temel soyut sınıf.
/// Tek bir örnek üzerinden erişim sağlar.
/// </summary>
public abstract class Singleton<T> where T : class, new()
{
    private static T _instance;

    /// <summary>
    /// Singleton örneğine erişim sağlar.
    /// </summary>
    public static T Instance => _instance ??= new T();
}
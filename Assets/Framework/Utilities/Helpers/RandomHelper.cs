namespace Ckn.Framework.Utilities.Helpers;
using System;

/// <summary>
/// Rastgele sayı üretimi için yardımcı statik sınıf.
/// </summary>
public static class RandomHelper
{
    private static readonly Random _random = new();

    /// <summary>
    /// Belirtilen aralıkta rastgele bir tam sayı döndürür.
    /// </summary>
    public static int Range(int min, int max)
    {
        return _random.Next(min, max);
    }
}
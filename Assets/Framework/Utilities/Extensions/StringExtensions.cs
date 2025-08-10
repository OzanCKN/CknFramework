namespace Ckn.Framework.Utilities.Extensions;
/// <summary>
/// String tipine yardımcı uzantı metotları sağlayan statik sınıf.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// String'in null veya boş olup olmadığını kontrol eder.
    /// </summary>
    public static bool IsNullOrEmpty(this string value)
    {
        return string.IsNullOrEmpty(value);
    }
}
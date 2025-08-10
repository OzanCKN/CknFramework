using Ckn.Framework.Core.Interfaces;

namespace Ckn.Framework.Core.Services;
/// <summary>
/// Konsola loglama işlemlerini gerçekleştiren servis.
/// </summary>
public class LoggerService : ILoggerService
{
    /// <inheritdoc/>
    public void Initialize() { }

    /// <inheritdoc/>
    public void Shutdown() { }

    /// <inheritdoc/>
    public void Log(string message) => Console.WriteLine($"[LOG] {message}");

    /// <inheritdoc/>
    public void LogWarning(string message) => Console.WriteLine($"[WARN] {message}");

    /// <inheritdoc/>
    public void LogError(string message) => Console.WriteLine($"[ERROR] {message}");
}
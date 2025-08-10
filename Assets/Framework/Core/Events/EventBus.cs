namespace Ckn.Framework.Core.Events;
using System;
using System.Collections.Generic;

/// <summary>
/// Modüller arası event tabanlı iletişimi sağlayan merkezi event sistemi.
/// </summary>
public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> _events = new();

    /// <summary>
    /// Belirtilen event tipine abone olmayı sağlar.
    /// </summary>
    public static void Subscribe<T>(Action<T> handler)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            _events[typeof(T)] = Delegate.Combine(existing, handler);
        else
            _events[typeof(T)] = handler;
    }

    /// <summary>
    /// Belirtilen event tipinden aboneliği kaldırır.
    /// </summary>
    public static void Unsubscribe<T>(Action<T> handler)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            _events[typeof(T)] = Delegate.Remove(existing, handler);
    }

    /// <summary>
    /// Belirtilen event tipini yayınlar.
    /// </summary>
    public static void Publish<T>(T evt)
    {
        if (_events.TryGetValue(typeof(T), out var handler))
            ((Action<T>)handler)?.Invoke(evt);
    }
}
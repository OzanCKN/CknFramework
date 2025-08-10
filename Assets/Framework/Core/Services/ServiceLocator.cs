namespace Ckn.Framework.Core.Services;

using Ckn.Framework.Core.Interfaces;
using System;
using System.Collections.Generic;

/// <summary>
/// Servislerin merkezi yönetimini sağlayan statik sınıf.
/// </summary>
public static class ServiceLocator
{
    private static readonly Dictionary<Type, IService> _services = new();

    /// <summary>
    /// Servisi kaydeder ve başlatır.
    /// </summary>
    public static void Register<T>(T service) where T : IService
    {
        _services[typeof(T)] = service;
        service.Initialize();
    }

    /// <summary>
    /// Kayıtlı servisi döndürür.
    /// </summary>
    public static T Get<T>() where T : IService
    {
        return (T)_services[typeof(T)];
    }

    /// <summary>
    /// Tüm servisleri kapatır ve temizler.
    /// </summary>
    public static void ShutdownAll()
    {
        foreach (var service in _services.Values)
            service.Shutdown();
        _services.Clear();
    }
}
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Same-instance DI binds. Register the concrete type first, then bind interfaces to it.
/// </summary>
public static class ServiceCollectionBindExtensions
{
    /// <summary>Maps <typeparamref name="TService"/> to the already-registered <typeparamref name="TImpl"/> instance.</summary>
    public static IServiceCollection TryBind<TService, TImpl>(this IServiceCollection services)
        where TService : class
        where TImpl : class, TService
    {
        services.TryAddSingleton<TService>(sp => sp.GetRequiredService<TImpl>());
        return services;
    }

    /// <summary>Replaces <typeparamref name="TService"/> with the already-registered <typeparamref name="TImpl"/> instance.</summary>
    public static IServiceCollection ReplaceBind<TService, TImpl>(this IServiceCollection services)
        where TService : class
        where TImpl : class, TService
    {
        services.Replace(ServiceDescriptor.Singleton<TService>(sp => sp.GetRequiredService<TImpl>()));
        return services;
    }

    /// <summary>
    /// Adds <typeparamref name="TImpl"/> to <c>IEnumerable&lt;TService&gt;</c>, reusing the registered instance.
    /// Duplicate implementation types are ignored.
    /// </summary>
    public static IServiceCollection TryEnumerateBind<TService, TImpl>(this IServiceCollection services)
        where TService : class
        where TImpl : class, TService
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<TService, TImpl>(sp => sp.GetRequiredService<TImpl>()));
        return services;
    }
}

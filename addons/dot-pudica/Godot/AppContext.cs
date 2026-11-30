using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using DotPudica.Core.Logging;
using DotPudica.Core.Runtime;
using DotPudica.Godot.Logging;
using DotPudica.Godot.Views;
using Microsoft.Extensions.DependencyInjection;

namespace DotPudica.Godot;

public sealed class AppContext : IDisposable
{
    private AppContextLifecycle _lifecycle;
    private GodotWindowManager? _windowManager;
    private ServiceProvider? _serviceProvider;

    public IServiceProvider Services => _serviceProvider
        ?? throw new InvalidOperationException("AppContext service provider is not available.");

    public GodotWindowManager WindowManager => _windowManager
        ?? throw new InvalidOperationException("WindowManager is not configured, please set windowManagerNode in Initialize");

    /// <summary>Initialize framework: configure logging, IoC container, window manager.</summary>
    public AppContext Initialize(
        Action<IServiceCollection>? configureServices = null,
        GodotWindowManager? windowManagerNode = null)
    {
        if (_lifecycle is not AppContextLifecycle.Uninitialized)
            throw new InvalidOperationException("AppContext can only be initialized once until disposed.");

        LogManager.Initialize(new GodotLogFactory());

        var services = new ServiceCollection();
        services.AddSingleton(this);
        if (windowManagerNode != null)
            services.AddSingleton<IWindowManager>(windowManagerNode);
        configureServices?.Invoke(services);
        _serviceProvider = services.BuildServiceProvider();

        _windowManager = windowManagerNode;
        _lifecycle = AppContextLifecycle.Running;
        return this;
    }

    public void Dispose()
    {
        if (_lifecycle is not AppContextLifecycle.Running)
            return;

        _lifecycle = AppContextLifecycle.Disposing;
        try
        {
            _windowManager?.Clear();
        }
        finally
        {
            _windowManager = null;
            _serviceProvider?.Dispose();
            _serviceProvider = null;
            _lifecycle = AppContextLifecycle.Uninitialized;
            FrameworkRuntime.Reset();
        }
    }

    private enum AppContextLifecycle
    {
        Uninitialized,
        Running,
        Disposing
    }
}

internal static class GodotAssemblyUnloadHook
{
    [ModuleInitializer]
    [SuppressMessage(
        "Performance",
        "CA2255:The 'ModuleInitializer' attribute should not be used in libraries",
        Justification = "Required so Godot host static caches clear on collectible ALC unload.")]
    internal static void Initialize()
    {
        FrameworkRuntime.RegisterHostUnloadHandler(static () => GodotTargetProxyFactory.Clear());
    }
}

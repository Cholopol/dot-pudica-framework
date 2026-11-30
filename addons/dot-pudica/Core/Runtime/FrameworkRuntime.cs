using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using DotPudica.Core.Binding;
using DotPudica.Core.Logging;
using DotPudica.Core.Messaging;

namespace DotPudica.Core.Runtime;

public static class FrameworkRuntime
{
    private static readonly object Gate = new();
    private static Action? _hostUnloadHandlers;
    private static bool _unloadHookRegistered;

    /// <summary>Extra host cleanup (e.g. Godot proxy factories).</summary>
    public static void RegisterHostUnloadHandler(Action handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        lock (Gate)
        {
            EnsureUnloadHook();
            _hostUnloadHandlers += handler;
        }
    }

    /// <summary>Reset messengers, converter cache, and logging.</summary>
    public static void Reset()
    {
        MessageBus.Reset();
        ConverterRegistry.Clear();
        LogManager.Reset();

        Action? hosts;
        lock (Gate)
            hosts = _hostUnloadHandlers;
        hosts?.Invoke();
        ClearJsonSerializerCache();
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2026:RequiresUnreferencedCode",
        Justification = "ClearCache is an optional runtime helper; missing members are skipped.")]
    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2075:UnrecognizedReflectionPattern",
        Justification = "The helper type name is a documented System.Text.Json implementation detail.")]
    private static void ClearJsonSerializerCache()
    {
        var type = typeof(JsonSerializerOptions).Assembly.GetType("System.Text.Json.JsonSerializerOptionsUpdateHandler");
        var clear = type?.GetMethod("ClearCache", BindingFlags.Public | BindingFlags.Static);
        if (clear == null)
            return;
        try
        {
            clear.Invoke(null, new object?[] { null });
        }
        catch
        {
        }
    }

    [ModuleInitializer]
    [SuppressMessage(
        "Performance",
        "CA2255:The 'ModuleInitializer' attribute should not be used in libraries",
        Justification = "Required so Godot's collectible ALC registers Unloading cleanup when the Core assembly loads.")]
    internal static void InitializeUnloadHook()
    {
        lock (Gate)
            EnsureUnloadHook();
    }

    private static void EnsureUnloadHook()
    {
        if (_unloadHookRegistered)
            return;

        var alc = AssemblyLoadContext.GetLoadContext(typeof(FrameworkRuntime).Assembly);
        alc!.Unloading += static _ => Reset();
        _unloadHookRegistered = true;
    }
}

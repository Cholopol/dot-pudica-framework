using Godot;

namespace DotPudica.Godot.Views;

public class WindowStateEventArgs : EventArgs
{
    public IWindow Window { get; }
    public WindowState OldState { get; }
    public WindowState NewState { get; }

    public WindowStateEventArgs(IWindow window, WindowState oldState, WindowState newState)
    {
        Window = window;
        OldState = oldState;
        NewState = newState;
    }
}

public interface ITransition
{
    ITransition OnStart(Action callback);
    ITransition OnEnd(Action callback);
    ITransition DisableAnimation(bool disabled);
    Task WaitForFinish();

    /// <summary>Abort a running transition and release any engine Callables (e.g. Tween callbacks).</summary>
    void Cancel();
}

public interface IBundle
{
    T Get<T>(string key);
    void Set<T>(string key, T value);
    bool ContainsKey(string key);
}

public class Bundle : IBundle
{
    private readonly Dictionary<string, object?> _data = new();

    public T Get<T>(string key)
    {
        if (_data.TryGetValue(key, out var value) && value is T typedValue)
            return typedValue;

        return default!;
    }

    public void Set<T>(string key, T value)
    {
        _data[key] = value;
    }

    public bool ContainsKey(string key) => _data.ContainsKey(key);
}

public interface IWindow
{
    event EventHandler? WindowVisibilityChanged;
    event EventHandler? WindowActivationChanged;
    event EventHandler? WindowDismissed;
    event EventHandler<WindowStateEventArgs>? StateChanged;

    string WindowName { get; set; }
    bool Created { get; }
    bool Dismissed { get; }
    bool IsDismissing { get; }
    bool IsWindowVisible { get; }
    bool IsWindowActivated { get; }
    WindowType WindowType { get; set; }
    IWindowManager? WindowManager { get; set; }

    void Create(IBundle? bundle = null);
    ITransition Show(bool ignoreAnimation = false);
    ITransition Hide(bool ignoreAnimation = false);
    ITransition Dismiss(bool ignoreAnimation = false);
}

public interface IWindowManager
{
    event EventHandler? StackChanged;

    IWindow? Current { get; }

    IReadOnlyList<IWindow> Stack { get; }

    int QueuedCount { get; }

    ITransition Show(IWindow window, bool ignoreAnimation = false);

    /// <summary>Forwards to <see cref="IWindow.Hide"/>; does not alter the stack.</summary>
    ITransition Hide(IWindow window, bool ignoreAnimation = false);

    /// <summary>Forwards to <see cref="IWindow.Dismiss"/>; stack removal happens via <see cref="IWindow.WindowDismissed"/> / Forget, not inside this call.</summary>
    ITransition Dismiss(IWindow window, bool ignoreAnimation = false);

    T? Find<T>() where T : class, IWindow;

    /// <summary>Dismiss matching windows (and matching queued popups).</summary>
    void Clear(Func<IWindow, bool>? predicate = null);

    /// <summary>Registers a per-type window pool.</summary>
    void ConfigurePool<TWindow>(int maxSize) where TWindow : GodotWindow, new();

    /// <summary>Registers a per-type window pool using a PackedScene path.</summary>
    void ConfigurePool<TWindow>(string scenePath, int maxSize) where TWindow : GodotWindow;

    /// <summary>Registers a per-type window pool using a PackedScene.</summary>
    void ConfigurePool<TWindow>(PackedScene scene, int maxSize) where TWindow : GodotWindow;

    /// <summary>Shows a pooled window, reusing the cached node when available.</summary>
    TWindow ShowPooled<TWindow>(IBundle? bundle = null, bool ignoreAnimation = false)
        where TWindow : GodotWindow;
}

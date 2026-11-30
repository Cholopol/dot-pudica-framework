namespace DotPudica.Core.Interactivity;

public sealed class InteractionEventArgs<T> : EventArgs
{
    public InteractionEventArgs(T context, Action? callback)
    {
        Context = context;
        Callback = callback;
    }

    public T Context { get; }

    public Action? Callback { get; }
}

public sealed class InteractionRequest
{
    public event EventHandler? Raised;

    public void Raise() => Raised?.Invoke(this, EventArgs.Empty);
}

public sealed class InteractionRequest<T>
{
    public event EventHandler<InteractionEventArgs<T>>? Raised;

    public void Raise(T context) => Raise(context, null);

    /// <summary>Raises the request with a completion callback the View must invoke.</summary>
    public void Raise(T context, Action<T>? callback)
    {
        var handler = Raised;
        if (handler is null)
            return;

        Action? wrapped = callback is null ? null : () => callback(context);
        handler(this, new InteractionEventArgs<T>(context, wrapped));
    }
}

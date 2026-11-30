using Microsoft.Extensions.DependencyInjection;

namespace DotPudica.Core.Services;

public interface ISceneScope : IAsyncDisposable, IDisposable
{
    IServiceProvider Services { get; }
}

public sealed class SceneScope : ISceneScope
{
    private readonly IServiceScope _scope;
    private bool _disposed;

    private SceneScope(IServiceScope scope)
    {
        _scope = scope;
    }

    public IServiceProvider Services => _scope.ServiceProvider;

    public static ISceneScope Create(IServiceProvider rootProvider)
    {
        ArgumentNullException.ThrowIfNull(rootProvider);
        var scopeFactory = rootProvider.GetRequiredService<IServiceScopeFactory>();
        return new SceneScope(scopeFactory.CreateScope());
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _scope.Dispose();
        _disposed = true;
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}

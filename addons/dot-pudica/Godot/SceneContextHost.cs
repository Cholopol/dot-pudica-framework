using Godot;
using DotPudica.Core.Services;
using DotPudica.Core.Threading;

namespace DotPudica.Godot;

public partial class SceneContextHost : Node, IServiceHost
{
    private ISceneScope? _scope;
    private SceneOperationScope? _operations;

    public ISceneScope Scope => _scope
        ?? throw new InvalidOperationException("SceneScope has not been created yet. Ensure the node has entered the scene tree.");

    public SceneOperationScope Operations => _operations
        ?? throw new InvalidOperationException("SceneOperationScope has not been created yet.");

    public IServiceProvider Services => Scope.Services;

    public override void _EnterTree()
    {
        var parent = GetParent()
            ?? throw new InvalidOperationException(
                "SceneContextHost must have a parent that is an IServiceHost before it enters the tree.");
        _scope = SceneScope.Create(parent.GetServices());
        _operations = new SceneOperationScope();
        base._EnterTree();
    }

    public override void _ExitTree()
    {
        _operations?.Dispose();
        _operations = null;
        _scope?.Dispose();
        _scope = null;
        base._ExitTree();
    }
}

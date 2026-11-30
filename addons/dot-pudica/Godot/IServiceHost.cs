using Godot;

namespace DotPudica.Godot;

/// <summary>A scene-tree node that owns an <see cref="IServiceProvider"/> for its subtree.</summary>
public interface IServiceHost
{
    IServiceProvider Services { get; }
}

public static class NodeServiceExtensions
{
    /// <summary>
    /// Walks this node and its parents for the nearest <see cref="IServiceHost"/>.
    /// The node must already be in the tree.
    /// </summary>
    public static IServiceProvider GetServices(this Node node)
    {
        ArgumentNullException.ThrowIfNull(node);
        for (Node? current = node; current != null; current = current.GetParent())
        {
            if (current is IServiceHost host)
                return host.Services;
        }

        throw new InvalidOperationException(
            $"No IServiceHost found above '{node.Name}'. Mount the node under a host such as the bootstrap root or a SceneContextHost.");
    }
}

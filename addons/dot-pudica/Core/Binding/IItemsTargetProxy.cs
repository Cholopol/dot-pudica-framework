namespace DotPudica.Core.Binding;

public interface IItemsTargetProxy : IDisposable
{
    void Add(object? item, int index);
    void RemoveAt(int index);
    void Move(int oldIndex, int newIndex);
    void Clear();
}

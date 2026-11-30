using System.Collections;

namespace DotPudica.Core.Binding;

public interface IVirtualizedItemsTargetProxy : IDisposable
{
    void SetItems(IList? items);
    void Refresh();
}

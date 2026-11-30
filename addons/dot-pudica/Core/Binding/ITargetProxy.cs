namespace DotPudica.Core.Binding;

public interface ITypedTargetProxy<TValue> : IDisposable
{
    TValue GetValue();
    void SetValue(TValue value);

    event EventHandler? ValueChanged;
}

public interface ITargetProxy : ITypedTargetProxy<object?>
{
}

namespace DotPudica.Core.ObjectPool;

public interface IObjectFactory<T> where T : class
{
    T Create(IObjectPool<T> pool);
    void Reset(T obj);
    bool Validate(T obj);
    void Destroy(T obj);
    /// <summary>Drop an idle pooled instance during <see cref="ObjectPool{T}.Release"/>.</summary>
    void Release(T obj);
}

public interface IObjectPool<T> : IDisposable where T : class
{
    T Allocate();
    void Free(T obj);
    int MaxSize { get; }
    /// <summary>Destroys idle instances and leaves the pool usable.</summary>
    void Release();
}

public interface IObjectPool : IDisposable
{
    object Allocate();
    void Free(object obj);
    void Release();
}

public class ObjectPool<T> : IObjectPool<T>, IObjectPool where T : class
{
    private readonly Entry[] _entries;
    private readonly int _initialSize;
    private readonly IObjectFactory<T> _factory;
    private bool _disposed;

    public int MaxSize { get; }
    public int InitialSize => _initialSize;

    public ObjectPool(IObjectFactory<T> factory, int initialSize = 0, int maxSize = 0)
    {
        if (maxSize <= 0)
            maxSize = Environment.ProcessorCount * 2;

        if (maxSize < initialSize)
            throw new ArgumentException("maxSize must be greater than or equal to initialSize");

        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _initialSize = initialSize;
        MaxSize = maxSize;
        _entries = new Entry[maxSize];

        for (int i = 0; i < initialSize; i++)
        {
            _entries[i].Value = factory.Create(this);
        }
    }

    public virtual T Allocate()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        for (int i = 0; i < _entries.Length; i++)
        {
            var value = _entries[i].Value;
            if (value == null)
                continue;

            if (Interlocked.CompareExchange(ref _entries[i].Value, null, value) == value)
                return value;
        }

        return _factory.Create(this);
    }

    public virtual void Free(T obj)
    {
        if (obj == null)
            return;

        if (_disposed || !_factory.Validate(obj))
        {
            _factory.Destroy(obj);
            return;
        }

        _factory.Reset(obj);

        for (int i = 0; i < _entries.Length; i++)
        {
            if (Interlocked.CompareExchange(ref _entries[i].Value, obj, null) == null)
                return;
        }

        _factory.Destroy(obj);
    }

    object IObjectPool.Allocate() => Allocate();
    void IObjectPool.Free(object obj) => Free((T)obj);
    void IObjectPool.Release() => Release();

    /// <summary>Drops idle instances without disposing the pool.</summary>
    public void Release()
    {
        if (_disposed)
            return;

        for (int i = 0; i < _entries.Length; i++)
        {
            var value = Interlocked.Exchange(ref _entries[i].Value, null);
            if (value != null)
                _factory.Release(value);
        }
    }

    protected virtual void Clear()
    {
        for (int i = 0; i < _entries.Length; i++)
        {
            var value = Interlocked.Exchange(ref _entries[i].Value, null);
            if (value != null)
                _factory.Destroy(value);
        }
    }

    public void Dispose()
    {
        Dispose(true);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            Clear();
            _disposed = true;
        }
    }

    private struct Entry
    {
        public T? Value;
    }
}

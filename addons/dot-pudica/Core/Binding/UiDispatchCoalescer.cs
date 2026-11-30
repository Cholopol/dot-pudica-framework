using System;

namespace DotPudica.Core.Binding;

internal sealed class UiDispatchCoalescer
{
    private long _version;

    public long CurrentVersion => Interlocked.Read(ref _version);

    public void AdvanceVersion() => Interlocked.Increment(ref _version);

    public Channel CreateChannel() => new();

    public sealed class Channel
    {
        internal long _version = -1;
        internal int _scheduled;

        public void Stamp(long version) => Interlocked.Exchange(ref _version, version);

        public bool TryStampIfNew(long version)
        {
            while (true)
            {
                var current = Interlocked.Read(ref _version);
                if (current == version)
                    return false;
                if (Interlocked.CompareExchange(ref _version, version, current) == current)
                    return true;
            }
        }

        public bool TryMarkQueued(Action post)
        {
            if (Interlocked.Exchange(ref _scheduled, 1) == 0)
            {
                post();
                return true;
            }
            return false;
        }

        public void ClearScheduled() => Interlocked.Exchange(ref _scheduled, 0);

        public void Clear() => Interlocked.Exchange(ref _version, -1);

        public void ClearIf(long version) => Interlocked.CompareExchange(ref _version, -1, version);

        public long ReadVersion() => Interlocked.Read(ref _version);
    }
}

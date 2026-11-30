using System;

namespace DotPudica.Core.Composition;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
public sealed class InjectAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ViewModelFactoryAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class SubscribeAttribute : Attribute
{
    public string EventPath { get; }

    public SubscribeAttribute(string eventPath)
    {
        EventPath = eventPath ?? throw new ArgumentNullException(nameof(eventPath));
    }
}

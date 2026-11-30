namespace DotPudica.Core.Binding.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class BindToAttribute : Attribute
{
    public string Path { get; }

    public BindingMode Mode { get; set; } = BindingMode.Default;

    public Type? Converter { get; set; }

    public string? Target { get; set; }

    public string? Signal { get; set; }

    public BindToAttribute(string path)
    {
        Path = path;
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class BindCommandAttribute : Attribute
{
    public string CommandName { get; }

    public string? Parameter { get; set; }

    public string? Signal { get; set; }

    public BindCommandAttribute(string commandName)
    {
        CommandName = commandName;
    }
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class ItemsSourceAttribute : Attribute
{
    public string Path { get; }

    public string ItemScene { get; }

    public int PoolSize { get; set; }

    public string? ItemCommand { get; set; }

    public ItemsSourceAttribute(string path, string itemScene)
    {
        Path = path;
        ItemScene = itemScene;
    }
}

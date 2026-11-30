namespace DotPudica.Core.Binding
{
    public enum BindingMode
    {
        Default = 0,

        OneWay,

        TwoWay,

        OneTime,

        OneWayToSource
    }
}

namespace DotPudica.Core.Logging
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warn,
        Error,
        Fatal
    }
}

namespace DotPudica.Core.Threading
{
    public enum AsyncOperationState
    {
        Idle,
        Running,
        Succeeded,
        Cancelled,
        Failed
    }
}

namespace DotPudica.Core.ViewModels
{
    public enum ViewModelOwnership
    {
        External,
        Owned
    }
}

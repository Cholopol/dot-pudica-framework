namespace DotPudica.Godot.Binding
{
    public enum RangeBindingProperty
    {
        Value,
        MinValue,
        MaxValue
    }
}

namespace DotPudica.Godot.Views
{
    public enum WindowState
    {
        None,
        CreateBegin,
        CreateEnd,
        EnterAnimationBegin,
        Visible,
        EnterAnimationEnd,
        ActivationAnimationBegin,
        Activated,
        ActivationAnimationEnd,
        PassivationAnimationBegin,
        Passivated,
        PassivationAnimationEnd,
        ExitAnimationBegin,
        Invisible,
        ExitAnimationEnd,
        DismissBegin,
        DismissEnd
    }

    public enum WindowType
    {
        Full,
        Popup,
        Dialog,
        Progress,
        QueuedPopup
    }
}

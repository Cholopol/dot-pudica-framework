using System;
using DotPudica.Core.ViewModels;

namespace DotPudica.Godot.Views;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class DotPudicaViewAttribute : Attribute
{
    public DotPudicaViewAttribute(Type viewModelType)
    {
        ViewModelType = viewModelType;
    }

    public Type ViewModelType { get; }

    public ViewModelOwnership Ownership { get; set; } = ViewModelOwnership.Owned;

    public bool AutoInitialize { get; set; } = true;

    public bool Pooled { get; set; }
}

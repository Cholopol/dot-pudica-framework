namespace DotPudica.Core.Binding;

public interface IValueConverter<TIn, TOut>
{
    TOut Convert(TIn value);
    TIn ConvertBack(TOut value);
}

public interface IValueConverter
{
    object? Convert(object? value, Type targetType);
    object? ConvertBack(object? value, Type targetType);
}

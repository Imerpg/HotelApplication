using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HotelApplication.ViewModels;

/// <summary>
/// Base class for all ViewModels in the application.
/// Implements <see cref="INotifyPropertyChanged"/> to notify the UI of property changes.
/// </summary>
public class ViewModelBase : INotifyPropertyChanged
{
    /// <summary>
    /// Event raised whenever a property value changes.
    /// The UI subscribes to this event to update bindings automatically.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event for the specified property.
    /// </summary>
    /// <param name="propertyName">
    /// The name of the property that changed. Automatically set by the compiler if not specified.
    /// </param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Sets a field value and raises <see cref="PropertyChanged"/> if the value changes.
    /// </summary>
    /// <typeparam name="T">Type of the field.</typeparam>
    /// <param name="field">Reference to the backing field.</param>
    /// <param name="value">New value to set.</param>
    /// <param name="propertyName">
    /// Name of the property. Automatically provided by the compiler if not specified.
    /// </param>
    /// <returns>True if the value was changed, false if it was already equal.</returns>
    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
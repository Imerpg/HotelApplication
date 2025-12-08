using System.Windows.Input;

namespace HotelApplication.Commands;

/// <summary>
/// Base class for all commands in the application.
/// Implements <see cref="ICommand"/> and provides common logic
/// for command execution and availability updates.
/// </summary>
public abstract class CommandBase : ICommand
{
    /// <summary>
    /// Raised whenever the result of <see cref="CanExecute"/> may have changed.
    /// The UI uses this event to enable or disable command-bound controls.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command can execute.
    /// By default, always returns true. Derived classes can override this
    /// to implement custom validation logic.
    /// </summary>
    /// <param name="parameter">
    /// Optional data supplied at execution time.
    /// This can be any object, depending on the binding context.
    /// </param>
    public virtual bool CanExecute(object? parameter)
    {
        return true;
    }

    /// <summary>
    /// Executes the command's action.
    /// Must be implemented by derived classes.
    /// </summary>
    /// <param name="parameter">
    /// Optional parameter passed from the UI (e.g., selected item, ID, context object).
    /// </param>
    public abstract void Execute(object? parameter);

    /// <summary>
    /// Triggers the <see cref="CanExecuteChanged"/> event,
    /// notifying the UI that the command’s executability may have changed.
    /// </summary>
    protected virtual void OnCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
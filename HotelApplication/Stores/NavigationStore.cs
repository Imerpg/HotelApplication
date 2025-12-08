using HotelApplication.ViewModels;

namespace HotelApplication.Stores;

/// <summary>
/// Store responsible for holding and managing the application's
/// currently active <see cref="ViewModelBase"/>.
/// </summary>
public class NavigationStore
{
    private ViewModelBase? _currentViewModel;

    /// <summary>
    /// Gets or sets the ViewModel currently displayed by the application.
    /// Setting this property triggers the <see cref="CurrentViewModelChanged"/> event.
    /// </summary>
    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            _currentViewModel = value;
            OnCurrentViewModelChanged();
        }
    }

    /// <summary>
    /// Event raised whenever <see cref="CurrentViewModel"/> is updated.
    /// Views or ViewModels can subscribe to this to react to navigation changes.
    /// </summary>
    public event Action? CurrentViewModelChanged;

    /// <summary>
    /// Invokes the <see cref="CurrentViewModelChanged"/> event.
    /// </summary>
    private void OnCurrentViewModelChanged()
    {
        CurrentViewModelChanged?.Invoke();
    }
}
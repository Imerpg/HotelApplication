using HotelApplication.Stores;
using HotelApplication.ViewModels;

namespace HotelApplication.Services;

/// <summary>
/// Service responsible for performing navigation by updating the application's
/// current <see cref="ViewModelBase"/> in the <see cref="NavigationStore"/>.
/// </summary>
public class NavigationService
{
    private readonly NavigationStore _navigationStore;
    private readonly Func<ViewModelBase> _createViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationService"/> class.
    /// </summary>
    /// <param name="navigationStore">
    /// The store holding the application's current active ViewModel.
    /// </param>
    /// <param name="createViewModel">
    /// A factory function used to instantiate the target ViewModel each time navigation occurs.
    /// </param>
    public NavigationService(NavigationStore navigationStore, Func<ViewModelBase> createViewModel)
    {
        _navigationStore = navigationStore;
        _createViewModel = createViewModel;
    }

    /// <summary>
    /// Performs navigation by replacing the current ViewModel
    /// with a newly created instance provided by the factory delegate.
    /// </summary>
    public void Navigate()
    {
        _navigationStore.CurrentViewModel = _createViewModel();
    }
}
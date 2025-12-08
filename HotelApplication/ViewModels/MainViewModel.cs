using HotelApplication.Models;
using HotelApplication.Stores;

namespace HotelApplication.ViewModels;

/// <summary>
/// The root ViewModel of the application.
/// Hosts the currently active ViewModel and reacts to navigation changes.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly NavigationStore _navigationStore;

    /// <summary>
    /// Gets the ViewModel currently displayed by the application.
    /// This property updates whenever the NavigationStore raises a change event.
    /// </summary>
    public ViewModelBase? CurrentViewModel => _navigationStore.CurrentViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// Subscribes to navigation change notifications so the UI is updated
    /// whenever the active ViewModel changes.
    /// </summary>
    public MainViewModel(NavigationStore navigationStore)
    {
        _navigationStore = navigationStore;
        _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;
    }

    /// <summary>
    /// Invoked when the NavigationStore updates its CurrentViewModel.
    /// Triggers a UI refresh for the <see cref="CurrentViewModel"/> binding.
    /// </summary>
    private void OnCurrentViewModelChanged()
    {
        OnPropertyChanged(nameof(CurrentViewModel));
    }
}
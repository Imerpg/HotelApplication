using HotelApplication.Models;
using HotelApplication.Stores;
using HotelApplication.ViewModels;

namespace HotelApplication.Services;

public class NavigationService(NavigationStore navigationStore, Func<ViewModelBase> createViewModel)
{
    private readonly NavigationStore _navigationStore = navigationStore;
    private readonly Func<ViewModelBase> _createViewModel = createViewModel;
    
    public void Navigate()
    {
        _navigationStore.CurrentViewModel = _createViewModel();
    }
}
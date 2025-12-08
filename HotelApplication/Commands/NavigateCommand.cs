using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.Stores;
using HotelApplication.ViewModels;

namespace HotelApplication.Commands;

public class NavigateCommand(NavigationService navigationService): CommandBase
{
    
    private NavigationService _navigationService = navigationService;
    
    
    public override void Execute(object? parameter)
    {
        _navigationService.Navigate();
    }
}
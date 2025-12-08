using HotelApplication.Services;

namespace HotelApplication.Commands;

/// <summary>
/// Command that triggers navigation to a different ViewModel
/// using the provided <see cref="NavigationService"/>.
/// </summary>
public class NavigateCommand : CommandBase
{
    private readonly NavigationService _navigationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigateCommand"/> class.
    /// Injects the <see cref="NavigationService"/> that will handle the navigation request.
    /// </summary>
    public NavigateCommand(NavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    /// <summary>
    /// Executes the navigation action using the assigned <see cref="NavigationService"/>.
    /// </summary>
    /// <param name="parameter">
    /// Optional parameter passed from the UI.
    /// Not used in this command, but included for consistency with the ICommand interface.
    /// </param>
    public override void Execute(object? parameter)
    {
        _navigationService.Navigate();
    }
}

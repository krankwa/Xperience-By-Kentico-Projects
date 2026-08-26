using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

namespace Edukate;

public class NavigationViewComponent : ViewComponent
{
    private readonly INavigationService navigationService;

    public NavigationViewComponent(INavigationService navigationService)
    {
        this.navigationService = navigationService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await navigationService.GetNavigationItems();
        return View("~/Components/Navigation/Navigation.cshtml", items);
    }
}
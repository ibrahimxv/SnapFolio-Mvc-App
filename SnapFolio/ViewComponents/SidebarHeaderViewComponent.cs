using Microsoft.AspNetCore.Mvc;
using SnapFolio.Application.Interfaces;

namespace SnapFolio.ViewComponents;

public class SidebarHeaderViewComponent : ViewComponent
{
    private readonly IHomeService _homeService;

    public SidebarHeaderViewComponent(IHomeService homeService)
    {
        _homeService = homeService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var profile = await _homeService.GetHeaderProfileAsync(HttpContext.RequestAborted);
        return View(profile);
    }
}


using Microsoft.AspNetCore.Mvc;

namespace PartyPhoto.Views.Shared.Components.PhotoComponent;

public class PhotoComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync((string, int) model)
    {
        return View("Default", model);
    }
}
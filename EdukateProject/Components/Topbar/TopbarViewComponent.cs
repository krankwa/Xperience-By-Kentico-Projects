using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

namespace Edukate;

public class TopbarViewComponent : ViewComponent
{
    private readonly IContentRetriever contentRetriever;

    public TopbarViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var contactInfo = (await contentRetriever.RetrieveContent<ContactInfo>())
            .FirstOrDefault();

        return View("~/Components/Topbar/Topbar.cshtml", new TopbarViewModel
        {
            Phone = contactInfo?.Phone ?? string.Empty,
            Email = contactInfo?.Email ?? string.Empty,
            TwitterUrl = contactInfo?.TwitterUrl ?? "#",
            FacebookUrl = contactInfo?.FacebookUrl ?? "#",
            LinkedInUrl = contactInfo?.LinkedInUrl ?? "#",
            InstagramUrl = contactInfo?.InstagramUrl ?? "#",
            YoutubeUrl = contactInfo?.YoutubeUrl ?? "#"
        });
    }
}
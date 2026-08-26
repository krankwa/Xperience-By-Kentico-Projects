using CMS.ContentEngine;
using Kentico.Content.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Kentico.Content.Web.Mvc.Routing;

namespace Edukate;

public class FooterViewComponent : ViewComponent
{
    private readonly IContentRetriever contentRetriever;
    private readonly INavigationService navigationService;
    private readonly ITaxonomyRetriever taxonomyRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;

    public FooterViewComponent(
        IContentRetriever contentRetriever,
        INavigationService navigationService,
        ITaxonomyRetriever taxonomyRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever)
    {
        this.contentRetriever = contentRetriever;
        this.navigationService = navigationService;
        this.taxonomyRetriever = taxonomyRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var contactInfo = (await contentRetriever.RetrieveContent<ContactInfo>())
            .FirstOrDefault();

        var taxonomy = await taxonomyRetriever.RetrieveTaxonomy(
            "CourseCategory", preferredLanguageRetriever.Get());

        var model = new FooterViewModel
        {
            Address = contactInfo?.Address ?? string.Empty,
            Phone = contactInfo?.Phone ?? string.Empty,
            Email = contactInfo?.Email ?? string.Empty,
            TwitterUrl = contactInfo?.TwitterUrl ?? "#",
            FacebookUrl = contactInfo?.FacebookUrl ?? "#",
            LinkedInUrl = contactInfo?.LinkedInUrl ?? "#",
            InstagramUrl = contactInfo?.InstagramUrl ?? "#",
            CourseCategories = taxonomy?.Tags?.Select(tag => tag.Title).ToList() ?? new(),
            QuickLinks = await navigationService.GetNavigationItems()
        };

        return View("~/Components/Footer/Footer.cshtml", model);
    }
}
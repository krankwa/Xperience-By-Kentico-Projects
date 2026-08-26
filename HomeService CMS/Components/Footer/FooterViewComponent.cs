using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Microsoft.AspNetCore.Mvc;

using HomePro;

namespace HomePro;

public class FooterViewComponent : ViewComponent
{
    private readonly INavigationService navigationService;
    private readonly IContentQueryExecutor contentQueryExecutor;

    public FooterViewComponent(
        INavigationService navigationService,
        IContentQueryExecutor contentQueryExecutor)
    {
        this.navigationService = navigationService;
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var builder = new ContentItemQueryBuilder()
            .ForContentType(SocialLink.CONTENT_TYPE_NAME);

        var socialLinks = await contentQueryExecutor.GetMappedResult<SocialLink>(
            builder,
            new ContentQueryExecutionOptions { ForPreview = false });

        var model = new FooterViewModel
        {
            CompanyLinks = await navigationService.GetNavigationItems(),
            SocialLinks = socialLinks
                .OrderBy(link => link.SocialOrder)
                .Select(link => new SocialLinkViewModel
                {
                    Platform = link.Platform,
                    Url = link.Url,
                    IconSvgMarkup = link.IconSvgMarkup ?? string.Empty
                })
                .ToList(),
            NewsletterSuccess = TempData["NewsletterSuccess"] as string ?? string.Empty
        };

        return View("~/Components/Footer/Footer.cshtml", model);
    }
}
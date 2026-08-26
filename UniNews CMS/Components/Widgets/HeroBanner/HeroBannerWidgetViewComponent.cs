using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using UniNews;

[assembly: RegisterWidget(
    identifier: HeroBannerWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(HeroBannerWidgetViewComponent),
    name: "Hero banner",
    propertiesType: typeof(HeroBannerWidgetProperties),
    Description = "Full-width UniNews hero with eyebrow, title, subtitle and CTA buttons.",
    IconClass = "icon-badge")]

namespace UniNews;

public class HeroBannerWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "UniNews.HeroBannerWidget";

    private readonly IContentRetriever contentRetriever;

    public HeroBannerWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(HeroBannerWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        //the property stores only the GUID of the chosen Assets item.
        var backgroundImageGuid = properties.BackgroundImage?
            .Select(imageReference => imageReference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (backgroundImageGuid != Guid.Empty)
        {
            var backgroundImageAssets = await contentRetriever.RetrieveContentByGuids<Assets>(
                new[] { backgroundImageGuid });

            imageUrl = backgroundImageAssets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        return View("~/Components/Widgets/HeroBanner/_HeroBannerWidget.cshtml",
            new HeroBannerWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Title = properties.Title,
                Subtitle = properties.Subtitle,
                ImageUrl = imageUrl
            });
    }
}

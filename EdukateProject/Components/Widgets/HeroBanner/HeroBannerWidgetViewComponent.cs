using CMS.ContentEngine;
using Edukate;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

[assembly: RegisterWidget(
    identifier: HeroBannerWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(HeroBannerWidgetViewComponent),
    name: "Hero banner",
    propertiesType: typeof(HeroBannerWidgetProperties),
    Description = "Edukate home hero with title, subtitle and course search.",
    IconClass = "icon-badge")]

namespace Edukate;

public class HeroBannerWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.HeroBannerWidget";

    private readonly IContentRetriever contentRetriever;
    private readonly ITaxonomyRetriever taxonomyRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;

    public HeroBannerWidgetViewComponent(
        IContentRetriever contentRetriever,
        ITaxonomyRetriever taxonomyRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever)
    {
        this.contentRetriever = contentRetriever;
        this.taxonomyRetriever = taxonomyRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(HeroBannerWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        //the property stores only the GUID of the chosen Assets item [L0625 §1]
        var backgroundImageGuid = properties.BackgroundImage?
            .Select(imageReference => imageReference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (backgroundImageGuid != Guid.Empty)
        {
            var backgroundImageAssets = await contentRetriever.RetrieveContentByGuids<Assets>(
                new[] { backgroundImageGuid });

            imageUrl = backgroundImageAssets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        var taxonomy = await taxonomyRetriever.RetrieveTaxonomy(
            "CourseCategory", preferredLanguageRetriever.Get());

        return View("~/Components/Widgets/HeroBanner/_HeroBannerWidget.cshtml",
            new HeroBannerWidgetViewModel
            {
                Title = properties.Title,
                Subtitle = properties.Subtitle,
                ImageUrl = imageUrl,
                Categories = taxonomy?.Tags?.Select(tag => tag.Title).ToList() ?? new()
            });
    }
}
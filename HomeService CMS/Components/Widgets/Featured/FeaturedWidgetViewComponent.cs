using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: FeaturedWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(FeaturedWidgetViewComponent),
    name: "Featured panel",
    propertiesType: typeof(FeaturedWidgetProperties),
    Description = "Navy panel with heading, lead and the six feature cards.",
    IconClass = "icon-star")]

namespace HomePro;

public class FeaturedWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.FeaturedWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;

    public FeaturedWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(FeaturedWidgetProperties properties)
    {
        var featureCardsQuery = new ContentItemQueryBuilder()
            .ForContentType(Feature.CONTENT_TYPE_NAME);

        var allFeatures = await contentQueryExecutor.GetMappedResult<Feature>(
            featureCardsQuery,
            new ContentQueryExecutionOptions { ForPreview = false });

        var model = new FeaturedWidgetViewModel
        {
            Heading = properties.Heading,
            Lead = properties.Lead,
            Cards = allFeatures.InEditorPickedOrder(
                    properties.Features,
                    featureCard => featureCard.SystemFields.ContentItemGUID)
                .Select(featureCard => new FeatureCardViewModel
                {
                    Title = featureCard.Title,
                    Description = featureCard.Description,
                    IconSvgMarkup = featureCard.IconSvgMarkup ?? string.Empty
                })
                .ToList()
        };
        return View("~/Components/Widgets/Featured/_FeaturedWidget.cshtml", model);
    }
}
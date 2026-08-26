using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using Edukate;

[assembly: RegisterWidget(
    identifier: FeatureSectionWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(FeatureSectionWidgetViewComponent),
    name: "Feature section",
    propertiesType: typeof(FeatureSectionWidgetProperties),
    Description = "\"Why Choose Us\" stripe with icon feature items and image.",
    IconClass = "icon-star")]

namespace Edukate;

public class FeatureSectionWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.FeatureSectionWidget";

    private static readonly string[] iconColors = { "bg-primary", "bg-secondary", "bg-warning" };

    private readonly IContentRetriever contentRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;

    public FeatureSectionWidgetViewComponent(
        IContentRetriever contentRetriever,
        IContentQueryExecutor contentQueryExecutor)
    {
        this.contentRetriever = contentRetriever;
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(FeatureSectionWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        var imageGuid = properties.Image?
            .Select(imageReference => imageReference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (imageGuid != Guid.Empty)
        {
            var imageAssets = await contentRetriever.RetrieveContentByGuids<Assets>(
                new[] { imageGuid });
            imageUrl = imageAssets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        var itemGuids = properties.FeatureItems?
            .Select(reference => reference.Identifier)
            .ToList() ?? new List<Guid>();

        var featureItems = new List<FeatureItemViewModel>();
        if (itemGuids.Count > 0)
        {
            var builder = new ContentItemQueryBuilder()
                .ForContentType(FeatureItem.CONTENT_TYPE_NAME, query =>
                    query.Where(where => where.WhereIn("ContentItemGUID", itemGuids)));

            var items = await contentQueryExecutor.GetMappedResult<FeatureItem>(
                builder, new ContentQueryExecutionOptions { ForPreview = false });

            featureItems = itemGuids
                .Select(guid => items.FirstOrDefault(item =>
                    item.SystemFields.ContentItemGUID == guid))
                .Where(item => item is not null)
                .Select((item, index) => new FeatureItemViewModel
                {
                    IconClass = item.IconClass,
                    Title = item.Title,
                    Text = item.Text,
                    ColorClass = iconColors[index % iconColors.Length]
                })
                .ToList();
        }

        return View("~/Components/Widgets/FeatureSection/_FeatureSectionWidget.cshtml",
            new FeatureSectionWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                BodyText = properties.BodyText,
                ImageUrl = imageUrl,
                FeatureItems = featureItems
            });
    }
}
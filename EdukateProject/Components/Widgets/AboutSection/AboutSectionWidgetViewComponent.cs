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
    identifier: AboutSectionWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(AboutSectionWidgetViewComponent),
    name: "About section",
    propertiesType: typeof(AboutSectionWidgetProperties),
    Description = "About stripe with image, text and fun-fact counters.",
    IconClass = "icon-i-circle")]

namespace Edukate;

public class AboutSectionWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.AboutSectionWidget";

    private readonly IContentRetriever contentRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;

    public AboutSectionWidgetViewComponent(
        IContentRetriever contentRetriever,
        IContentQueryExecutor contentQueryExecutor)
    {
        this.contentRetriever = contentRetriever;
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(AboutSectionWidgetProperties properties)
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

        var statGuids = properties.Stats?
            .Select(reference => reference.Identifier)
            .ToList() ?? new List<Guid>();

        var stats = new List<StatItemViewModel>();
        if (statGuids.Count > 0)
        {
            var builder = new ContentItemQueryBuilder()
                .ForContentType(StatItem.CONTENT_TYPE_NAME, query =>
                    query.Where(where => where.WhereIn("ContentItemGUID", statGuids)));

            var items = await contentQueryExecutor.GetMappedResult<StatItem>(
                builder, new ContentQueryExecutionOptions { ForPreview = false });

            //keep the editor's selection order, not the query's return order
            stats = statGuids
                .Select(guid => items.FirstOrDefault(item =>
                    item.SystemFields.ContentItemGUID == guid))
                .Where(item => item is not null)
                .Select(item => new StatItemViewModel
                {
                    Value = item.Value,
                    Label = item.Label,
                    ColorClass = string.IsNullOrEmpty(item.ColorClass) ? "bg-primary" : item.ColorClass
                })
                .ToList();
        }

        return View("~/Components/Widgets/AboutSection/_AboutSectionWidget.cshtml",
            new AboutSectionWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                BodyText = properties.BodyText,
                ImageUrl = imageUrl,
                Stats = stats
            });
    }
}
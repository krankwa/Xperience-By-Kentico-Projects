using System;
using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using HomePro;
using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

[assembly: RegisterWidget(
    identifier: HeroWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(HeroWidgetViewComponent),
    name: "Hero",
    propertiesType: typeof(HeroWidgetProperties),
    Description = "Navy hero panel with tagline, title, selling points, highlights and call button.",
    IconClass = "icon-home")]

namespace HomePro;

public class HeroWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.HeroWidget";
    private readonly IContentRetriever contentRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;

    public HeroWidgetViewComponent(
        IContentRetriever contentRetriever,
        IContentQueryExecutor contentQueryExecutor)
    {
        this.contentRetriever = contentRetriever;
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(HeroWidgetProperties properties)
    {
        var model = new HeroWidgetViewModel
        {
            Tagline = properties.Tagline,
            Title = properties.Title,
            ButtonText = properties.ButtonText,
            ButtonUrl = properties.ButtonUrl,
            LeftImageUrl = await ResolveAssetUrl(properties.LeftImage),
            RightImageUrl = await ResolveAssetUrl(properties.RightImage)
        };

        //from ordering helper
        var allSellingPoints = await contentRetriever.RetrieveContent<SellingPoint>();
        model.SellingPoints = allSellingPoints
            .InEditorPickedOrder(
                properties.SellingPoints,
                sellingPoint => sellingPoint.SystemFields.ContentItemGUID)
            .Select(sellingPoint => sellingPoint.Label)
            .ToList();

        // unordered
        var highlightsQuery = new ContentItemQueryBuilder()
            .ForContentType(Highlight.CONTENT_TYPE_NAME);
        var allHighlights = await contentQueryExecutor.GetMappedResult<Highlight>(
            highlightsQuery,
            new ContentQueryExecutionOptions { ForPreview = false });

        //from ordering helper
        model.Highlights = allHighlights
            .InEditorPickedOrder(
                properties.Highlights,
                highlightItem => highlightItem.SystemFields.ContentItemGUID)
            .Select(highlightItem => new HighlightItemViewModel
            {
                Label = highlightItem.Label,
                IconSvgMarkup = highlightItem.IconSvgMarkup ?? string.Empty
            })
            .ToList();

        return View("~/Components/Widgets/Hero/_HeroWidget.cshtml", model);
    }
    private async Task<string> ResolveAssetUrl(System.Collections.Generic.IEnumerable<CMS.ContentEngine.ContentItemReference> reference)
    {
        // GUID → asset item → URL string;
        var guid = reference?.Select(item => item.Identifier).FirstOrDefault() ?? Guid.Empty;
        if(guid == Guid.Empty)
        {
            return string.Empty;
        }

        var assets = await contentRetriever.RetrieveContentByGuids<Assets>(new[] { guid });

        return assets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
    }
}
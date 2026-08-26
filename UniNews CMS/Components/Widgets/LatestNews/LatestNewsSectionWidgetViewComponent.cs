using CMS.ContentEngine;
using Kentico.PageBuilder.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using UniNews;

[assembly: RegisterWidget(
    identifier: LatestNewsSectionWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(LatestNewsSectionWidgetViewComponent),
    name: "Latest news section",
    propertiesType: typeof(LatestNewsSectionWidgetProperties),
    Description = "Lists the newest News Articles from the Content hub.",
    IconClass = "icon-newspaper")]

namespace UniNews;

public class LatestNewsSectionWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "UniNews.LatestNewsSectionWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;

    public LatestNewsSectionWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(
        LatestNewsSectionWidgetProperties properties)
    {
        //build the query for the REUSABLE News Article type.
        var builder = new ContentItemQueryBuilder()
            .ForContentType(NewsArticle.CONTENT_TYPE_NAME, query =>
            {
                if (properties.SkipFirst > 0)
                {
                    //skip the first N, then take TopN — this is the "More Stories" row.
                    query.Offset(properties.SkipFirst, properties.TopN);
                }
                else
                {
                    query.TopN(properties.TopN);
                }

                query.WithLinkedItems(1);   //pull the linked Assets image too
            });

        //forPreview FALSE — true would leak draft/unapproved content to the front end.
        var articles = await contentQueryExecutor.GetMappedResult<NewsArticle>(
            builder,
            new ContentQueryExecutionOptions { ForPreview = false });

        var model = new LatestNewsSectionWidgetViewModel
        {
            Title = properties.Title,
            ButtonText = properties.ButtonText,
            ButtonUrl = properties.ButtonUrl
        };

        foreach (var article in articles)
        {
            model.NewsItems.Add(new NewsItemViewModel
            {
                //system column XbyK adds to every content item — used for /news/{guid}
                ContentItemGuid = article.SystemFields.ContentItemGUID,
                Title = article.Title,
                Description = article.Description,
                Author = article.Author,
                ImageUrl = article.Image?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty
            });
        }

        return View("~/Components/Widgets/LatestNews/_LatestNewsSectionWidget.cshtml", model);
    }
}
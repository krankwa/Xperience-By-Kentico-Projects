using System;
using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;

using Kentico.Content.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

namespace Edukate;

public class CourseDetailViewComponent : ViewComponent
{
    private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;
    private readonly IWebsiteChannelContext channelContext;

    public CourseDetailViewComponent(
        IWebPageDataContextRetriever webPageDataContextRetriever,
        IContentQueryExecutor contentQueryExecutor,
        IWebsiteChannelContext channelContext)
    {
        this.webPageDataContextRetriever = webPageDataContextRetriever;
        this.contentQueryExecutor = contentQueryExecutor;
        this.channelContext = channelContext;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var currentPage = webPageDataContextRetriever.Retrieve().WebPage;

        var builder = new ContentItemQueryBuilder()
            .ForContentType(CoursePage.CONTENT_TYPE_NAME, query => query
                .ForWebsite(channelContext.WebsiteChannelName)
                .Where(where => where.WhereEquals(nameof(WebPageFields.WebPageItemID),
                    currentPage.WebPageItemID))
                .WithLinkedItems(1)   //pull the linked Assets for DetailImage
                .TopN(1));

        var course = (await contentQueryExecutor.GetMappedWebPageResult<CoursePage>(
                builder,
                new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview }))
            .FirstOrDefault();

        var model = new CourseDetailViewModel
        {
            CourseTitle = course?.CourseTitle ?? string.Empty,
            ImageUrl = course?.DetailImage?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
            DescriptionParagraphs = (course?.Description ?? string.Empty)
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(paragraph => paragraph.Trim())
                .Where(paragraph => paragraph.Length > 0)
                .ToList()
        };

        return View("~/Components/CourseDetail/CourseDetail.cshtml", model);
    }
}
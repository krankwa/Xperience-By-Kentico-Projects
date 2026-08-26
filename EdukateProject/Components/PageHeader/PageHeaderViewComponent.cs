using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Kentico.Content.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Kentico.Content.Web.Mvc.Routing;
using System;

namespace Edukate;

public class PageHeaderViewComponent : ViewComponent
{
    private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;
    private readonly ITaxonomyRetriever taxonomyRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
    private readonly IWebsiteChannelContext channelContext;

    public PageHeaderViewComponent(
        IWebPageDataContextRetriever webPageDataContextRetriever,
        IContentQueryExecutor contentQueryExecutor,
        ITaxonomyRetriever taxonomyRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever,
        IWebsiteChannelContext channelContext)
    {
        this.webPageDataContextRetriever = webPageDataContextRetriever;
        this.contentQueryExecutor = contentQueryExecutor;
        this.taxonomyRetriever = taxonomyRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
        this.channelContext = channelContext;
    }

    public async Task<IViewComponentResult> InvokeAsync(string contentTypeName)
    {
        var currentPage = webPageDataContextRetriever.Retrieve().WebPage;

        var builder = new ContentItemQueryBuilder()
            .ForContentType(contentTypeName, query => query
                .ForWebsite(channelContext.WebsiteChannelName)
                .Where(where => where.WhereEquals(nameof(WebPageFields.WebPageItemID),
                    currentPage.WebPageItemID))
                .TopN(1));

        //ForPreview follows the channel context so Page Builder edit mode sees drafts
        var page = (await contentQueryExecutor.GetMappedWebPageResult<IPageHeader>(
                builder,
                new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview }))
            .FirstOrDefault();

        var taxonomy = await taxonomyRetriever.RetrieveTaxonomy(
            "CourseCategory", preferredLanguageRetriever.Get());

        var courseBuilder = new ContentItemQueryBuilder()
            .ForContentType(CoursePage.CONTENT_TYPE_NAME, query => query
                .ForWebsite(channelContext.WebsiteChannelName));

        var courses = await contentQueryExecutor.GetMappedWebPageResult<CoursePage>( courseBuilder, new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview });

        var durations = courses
            .Select(course => course.Duration?.Trim())
            .Where(duration => !string.IsNullOrEmpty(duration))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(duration => duration, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var activeCategory = HttpContext.Request.Query["category"].ToString();
        var activeDuration = HttpContext.Request.Query["duration"].ToString();

        return View("~/Components/PageHeader/PageHeader.cshtml", new PageHeaderViewModel
        {
            Title = page?.HeaderTitle ?? string.Empty,
            Categories = taxonomy?.Tags?.Select(tag => tag.Title).ToList() ?? new(),
            Durations = durations,
            ActiveCategory = activeCategory,
            ActiveDuration = activeDuration
        });
    }
}
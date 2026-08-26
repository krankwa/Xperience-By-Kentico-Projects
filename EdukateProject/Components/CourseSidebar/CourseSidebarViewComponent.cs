using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Kentico.Content.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Kentico.Content.Web.Mvc.Routing;

namespace Edukate;

public class CourseSidebarViewComponent : ViewComponent
{
    private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
    private readonly IContentQueryExecutor contentQueryExecutor;
    private readonly ITaxonomyRetriever taxonomyRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
    private readonly IWebsiteChannelContext channelContext;

    public CourseSidebarViewComponent(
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

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var currentPage = webPageDataContextRetriever.Retrieve().WebPage;
        var options = new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview };

        //all published courses once — the current page's panel data AND the category counts
        var allCoursesBuilder = new ContentItemQueryBuilder()
            .ForContentType(CoursePage.CONTENT_TYPE_NAME, query => query
                .ForWebsite(channelContext.WebsiteChannelName));

        var allCourses = (await contentQueryExecutor.GetMappedWebPageResult<CoursePage>(
            allCoursesBuilder, options)).ToList();

        var course = allCourses.FirstOrDefault(c =>
            c.SystemFields.WebPageItemID == currentPage.WebPageItemID);

        var tagCounts = allCourses
            .SelectMany(c => c.Category ?? Enumerable.Empty<TagReference>())
            .GroupBy(tag => tag.Identifier)
            .ToDictionary(group => group.Key, group => group.Count());

        var taxonomy = await taxonomyRetriever.RetrieveTaxonomy(
            "CourseCategory", preferredLanguageRetriever.Get());

        var model = new CourseSidebarViewModel
        {
            Instructor = course?.Instructor ?? string.Empty,
            Rating = course?.Rating ?? 0,
            ReviewCount = course?.ReviewCount ?? 0,
            Lectures = course?.Lectures ?? 0,
            Duration = course?.Duration ?? string.Empty,
            SkillLevel = course?.SkillLevel ?? string.Empty,
            Language = course?.Language ?? string.Empty,
            Price = course?.Price ?? 0,
            Categories = taxonomy?.Tags?
                .Select(tag => new CategoryCountViewModel
                {
                    Name = tag.Title,
                    Count = tagCounts.TryGetValue(tag.Identifier, out var count) ? count : 0
                })
                .ToList() ?? new()
        };

        return View("~/Components/CourseSidebar/CourseSidebar.cshtml", model);
    }
}
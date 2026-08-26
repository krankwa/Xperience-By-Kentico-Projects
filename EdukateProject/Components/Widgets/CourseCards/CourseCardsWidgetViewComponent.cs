using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Edukate;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Data;

[assembly: RegisterWidget(
    identifier: CourseCardsWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(CourseCardsWidgetViewComponent),
    name: "Course cards",
    propertiesType: typeof(CourseCardsWidgetProperties),
    Description = "Course cards from published courses — carousel, grid, related or recent list.",
    IconClass = "icon-graduate-cap")]

namespace Edukate;

public class CourseCardsWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.CourseCardsWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;
    private readonly IWebPageUrlRetriever urlRetriever;
    private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
    private readonly IWebsiteChannelContext channelContext;
    private readonly ITaxonomyRetriever taxonomyRetriever;
    public CourseCardsWidgetViewComponent(
        IContentQueryExecutor contentQueryExecutor,
        IWebPageUrlRetriever urlRetriever,
        IWebPageDataContextRetriever webPageDataContextRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever,
        IWebsiteChannelContext channelContext,
        ITaxonomyRetriever taxonomyRetriever)
    {
        this.contentQueryExecutor = contentQueryExecutor;
        this.urlRetriever = urlRetriever;
        this.webPageDataContextRetriever = webPageDataContextRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
        this.channelContext = channelContext;
        this.taxonomyRetriever = taxonomyRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(CourseCardsWidgetProperties properties)
    {
        var language = preferredLanguageRetriever.Get();

        var builder = new ContentItemQueryBuilder()
            .ForContentType(CoursePage.CONTENT_TYPE_NAME, query => query
                .ForWebsite(channelContext.WebsiteChannelName)
                .WithLinkedItems(1));   //pull the linked Assets for CardImage

        var courses = (await contentQueryExecutor.GetMappedWebPageResult<CoursePage>(
                builder,
                new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview }))
            .OrderBy(course => course.SystemFields.WebPageItemOrder)
            .ToList();

        //"related" sits on a course page — never recommend the page you are on
        if (properties.DisplayMode == "related"
            && webPageDataContextRetriever.TryRetrieve(out var context))
        {
            courses = courses
                .Where(course => course.SystemFields.WebPageItemID != context.WebPage.WebPageItemID)
                .ToList();
        }


        var activeCategory = string.Empty;
        var activeDuration = string.Empty;
        if (properties.DisplayMode == "grid")
        {
            var requested = HttpContext.Request.Query["Category"].ToString();
            if (!string.IsNullOrWhiteSpace(requested))
            {
                var taxonomy = await taxonomyRetriever.RetrieveTaxonomy("CourseCategory", language);
                var tag = taxonomy?.Tags?.FirstOrDefault(t => string.Equals(t.Title, requested, StringComparison.OrdinalIgnoreCase));

                if (tag != null)
                {
                    courses = courses
                        .Where(course => course.Category?.Any(c => c.Identifier == tag.Identifier) == true)
                        .ToList();
                    activeCategory = tag.Title;
                }
            }
        }
        //pagination logic
        var page = 1;
        var totalPages = 1;
        List<CoursePage> visible;
        var requestedDuration = HttpContext.Request.Query["duration"].ToString();
        if (!string.IsNullOrWhiteSpace(requestedDuration))
        {
            var matched = courses
                .Where(course => string.Equals(course.Duration?.Trim(), requestedDuration.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matched.Count > 0)
            {
                courses = matched;
                activeDuration = matched[0].Duration.Trim();
            }

        }

        if (properties.DisplayMode == "grid")
        {
            var pageSize = Math.Max(1, properties.PageSize);
            totalPages = Math.Max(1, (int)Math.Ceiling(courses.Count / (double)pageSize));
            int.TryParse(HttpContext.Request.Query["page"], out page);
            page = Math.Clamp(page < 1 ? 1 : page, 1, totalPages);

            visible = courses.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
        else
        {
            visible = courses.Take(properties.TopN).ToList();
        }


            var cards = new List<CourseCardViewModel>();
        foreach (var course in visible)
        {
            var url = await urlRetriever.Retrieve(
                course.SystemFields.WebPageItemGUID, language);

            cards.Add(new CourseCardViewModel
            {
                Title = course.CourseTitle,
                Instructor = course.Instructor,
                Rating = course.Rating,
                ReviewCount = course.ReviewCount,
                ImageUrl = course.CardImage?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
                Url = url?.RelativePath ?? "#"
            });
        }

        return View("~/Components/Widgets/CourseCards/_CourseCardsWidget.cshtml",
            new CourseCardsWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Title = properties.Title,
                DisplayMode = properties.DisplayMode,
                Courses = cards,
                ActiveCategory = activeCategory,
                ActiveDuration = activeDuration,
                Page = page,
                TotalPages = totalPages,
            });
    }
}
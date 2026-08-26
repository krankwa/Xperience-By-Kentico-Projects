using System;
using System.Linq;
using System.Threading.Tasks;

using CMS.Websites;

using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: BlogSectionWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(BlogSectionWidgetViewComponent),
    name: "Blog section",
    propertiesType: typeof(BlogSectionWidgetProperties),
    Description = "Newest blog posts as cards linking to their own pages.",
    IconClass = "icon-newspaper")]

namespace HomePro;

public class BlogSectionWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.BlogSectionWidget";

    private readonly IContentRetriever contentRetriever;
    private readonly IWebPageUrlRetriever urlRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;

    public BlogSectionWidgetViewComponent(
        IContentRetriever contentRetriever,
        IWebPageUrlRetriever urlRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever)
    {
        this.contentRetriever = contentRetriever;
        this.urlRetriever = urlRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(BlogSectionWidgetProperties properties)
    {
        var language = preferredLanguageRetriever.Get();

        var posts = (await contentRetriever.RetrievePages<BlogPost>(
                new RetrievePagesParameters { LinkedItemsMaxLevel = 1 }))
            .OrderByDescending(post => post.PublishDate)
            .Take(properties.TopN > 0 ? properties.TopN : 3)
            .ToList();

        var model = new BlogSectionWidgetViewModel
        {
            Heading = properties.Heading,
            Lead = properties.Lead,
            ButtonText = properties.ButtonText,
            ButtonUrl = properties.ButtonUrl
        };

        foreach (var post in posts)
        {
            var url = await urlRetriever.Retrieve(post.SystemFields.WebPageItemGUID, language);

            model.Posts.Add(new BlogCardViewModel
            {
                Title = post.Title,
                Date = post.PublishDate.ToString("dd MMM yyyy"),
                Summary = post.summary,
                ThumbnailUrl = post.Thumbnail?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
                Url = url?.RelativePath ?? "#",
                Tags = (post.Tags ?? string.Empty)
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .ToList()
            });
        }

        return View("~/Components/Widgets/BlogSection/_BlogSectionWidget.cshtml", model);
    }
}


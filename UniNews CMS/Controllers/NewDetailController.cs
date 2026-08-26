using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

namespace UniNews;

public class NewsDetailController : Controller
{
    // ContentRetriever: simple read by GUID + built-in cache → the right tool here
    private readonly IContentRetriever contentRetriever;

    public NewsDetailController(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IActionResult> Index(string guid)
    {
        if (!Guid.TryParse(guid, out var contentItemGuid))
        {
            return NotFound();
        }

        // LinkedItemsMaxLevel 1 loads the linked Assets item — without it
        // article.Image comes back empty and the detail page shows no image.
        var articles = await contentRetriever.RetrieveContentByGuids<NewsArticle>(
            new[] { contentItemGuid },
            new RetrieveContentParameters
            {
                LinkedItemsMaxLevel = 1
            });

        var article = articles.FirstOrDefault();

        if (article is null)
        {
            return NotFound();
        }

        var model = new NewsItemViewModel
        {
            ContentItemGuid = article.SystemFields.ContentItemGUID,
            Title = article.Title,
            Description = article.Description,
            Author = article.Author,
            ImageUrl = article.Image?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty
        };

        return View(model);   // Views/NewsDetail/Index.cshtml
    }
}
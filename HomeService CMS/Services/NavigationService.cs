using CMS.Helpers;
using CMS.Websites;
using CMS.Websites.Routing;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Components.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HomePro;

public class NavigationService : INavigationService
{
    private readonly IContentRetriever contentRetriever;
    private readonly IWebPageUrlRetriever urlRetriever;
    private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
    private readonly IWebsiteChannelContext channelContext;
    private readonly IProgressiveCache cache;

    public NavigationService(
        IContentRetriever contentRetriever,
        IWebPageUrlRetriever urlRetriever,
        IPreferredLanguageRetriever preferredLanguageRetriever,
        IWebsiteChannelContext channelContext,
        IProgressiveCache cache)
    {
        this.contentRetriever = contentRetriever;
        this.urlRetriever = urlRetriever;
        this.preferredLanguageRetriever = preferredLanguageRetriever;
        this.channelContext = channelContext;
        this.cache = cache;
    }

    public async Task<List<NavigationItemViewModel>> GetNavigationItems()
    {
        return await cache.LoadAsync(
            async cacheSettings =>
            {
                var items = await BuildNavigationItems();
                cacheSettings.CacheDependency = CacheHelper.GetCacheDependency(
                    $"webpageitem|bychannel|{channelContext.WebsiteChannelName}|bycontenttype|{Navlink.CONTENT_TYPE_NAME}");
                return items;
            },
            new CacheSettings(10, "homepro.navigation", channelContext.WebsiteChannelName)
         );
    }

    private async Task<List<NavigationItemViewModel>> BuildNavigationItems()
    {
        var language = preferredLanguageRetriever.Get();

        var navLinks = (await contentRetriever.RetrievePages<Navlink>())
            .OrderBy(link => link.SystemFields.WebPageItemOrder)
            .ToList();

        var result = new List<NavigationItemViewModel>();
        foreach (var link in navLinks)
        {
            result.Add(new NavigationItemViewModel
            {
                Name = link.LinkText,
                Url = await ResolveUrl(link, language)
            });
        }
        return result;
    }

    private async Task<string> ResolveUrl(Navlink link, string language)
    {
        // guard the chain — by fallbacking to emptyu
        var targetGuid = link.TargetPage?
            .Select(page => page.WebPageGuid)
            .FirstOrDefault() ?? Guid.Empty;

        if (targetGuid == Guid.Empty)
        {
            return "#";
        }

        var url = await urlRetriever.Retrieve(targetGuid, language);
        return url?.RelativePath ?? "#";
    }

}
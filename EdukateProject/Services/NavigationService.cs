using CMS.ContentEngine;
using CMS.Helpers;
using CMS.Websites;
using CMS.Websites.Routing;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Edukate;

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
                    $"webpageitem|bychannel|{channelContext.WebsiteChannelName}|bycontenttype|{NavLink.CONTENT_TYPE_NAME}");
                return items;
            },
            new CacheSettings(10, "edukate.navigation", channelContext.WebsiteChannelName));
    }

    private async Task<List<NavigationItemViewModel>> BuildNavigationItems()
    {
        var language = preferredLanguageRetriever.Get();

        var navLinks = (await contentRetriever.RetrievePages<NavLink>())
            .OrderBy(link => link.SystemFields.WebPageItemOrder)
            .ToList();

        //items whose parent is NOT another NavLink
        var navLinkIds = new HashSet<int>(navLinks.Select(l => l.SystemFields.WebPageItemID));
        var topLevel = navLinks.Where(l => !navLinkIds.Contains(l.SystemFields.WebPageItemParentID));

        var result = new List<NavigationItemViewModel>();
        foreach (var link in topLevel)
        {
            result.Add(await MapWithChildren(link, navLinks, language));
        }
        return result;
    }

    private async Task<NavigationItemViewModel> MapWithChildren(
        NavLink link, List<NavLink> allLinks, string language)
    {
        var model = new NavigationItemViewModel
        {
            Name = link.Name,
            Url = await ResolveUrl(link, language)
        };

        var children = allLinks
            .Where(l => l.SystemFields.WebPageItemParentID == link.SystemFields.WebPageItemID);
        foreach (var child in children)
        {
            model.Children.Add(await MapWithChildren(child, allLinks, language));
        }
        return model;
    }

    private async Task<string> ResolveUrl(NavLink link, string language)
    {
        //guard the chain — a NavLink saved without a target must not crash the whole menu
        var targetGuid = link.Page?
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
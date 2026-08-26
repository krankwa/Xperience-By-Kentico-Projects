using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using Edukate;

[assembly: RegisterWidget(
    identifier: FacultyWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(FacultyWidgetViewComponent),
    name: "Faculty carousel",
    propertiesType: typeof(FacultyWidgetProperties),
    Description = "Instructors carousel from Faculty Member items.",
    IconClass = "icon-users")]

namespace Edukate;

public class FacultyWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.FacultyWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;

    public FacultyWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(FacultyWidgetProperties properties)
    {
        var memberGuids = properties.Members?
            .Select(reference => reference.Identifier)
            .ToList() ?? new List<Guid>();

        var members = new List<FacultyMemberViewModel>();
        if (memberGuids.Count > 0)
        {
            var builder = new ContentItemQueryBuilder()
                .ForContentType(FacultyMember.CONTENT_TYPE_NAME, query => query
                    .Where(where => where.WhereIn("ContentItemGUID", memberGuids))
                    .WithLinkedItems(1));   //pull the linked Assets photo

            var items = await contentQueryExecutor.GetMappedResult<FacultyMember>(
                builder, new ContentQueryExecutionOptions { ForPreview = false });

            members = memberGuids
                .Select(guid => items.FirstOrDefault(item =>
                    item.SystemFields.ContentItemGUID == guid))
                .Where(item => item is not null)
                .Select(item => new FacultyMemberViewModel
                {
                    ImageUrl = item.Photo?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
                    Name = item.Name,
                    Specialization = item.Specialization,
                    TwitterUrl = string.IsNullOrEmpty(item.TwitterUrl) ? "#" : item.TwitterUrl,
                    FacebookUrl = string.IsNullOrEmpty(item.FacebookUrl) ? "#" : item.FacebookUrl,
                    LinkedInUrl = string.IsNullOrEmpty(item.LinkedInUrl) ? "#" : item.LinkedInUrl,
                    InstagramUrl = string.IsNullOrEmpty(item.InstagramUrl) ? "#" : item.InstagramUrl,
                    YoutubeUrl = string.IsNullOrEmpty(item.YoutubeUrl) ? "#" : item.YoutubeUrl
                })
                .ToList();
        }

        return View("~/Components/Widgets/Faculty/_FacultyWidget.cshtml",
            new FacultyWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                Members = members
            });
    }
}
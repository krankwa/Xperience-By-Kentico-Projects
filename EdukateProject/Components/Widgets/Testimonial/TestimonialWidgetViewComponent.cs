using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using Edukate;

[assembly: RegisterWidget(
    identifier: TestimonialWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(TestimonialWidgetViewComponent),
    name: "Testimonial section",
    propertiesType: typeof(TestimonialWidgetProperties),
    Description = "Student testimonial carousel from Testimonial items.",
    IconClass = "icon-bubble")]

namespace Edukate;

public class TestimonialWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.TestimonialWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;

    public TestimonialWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(TestimonialWidgetProperties properties)
    {
        var testimonialGuids = properties.Testimonials?
            .Select(reference => reference.Identifier)
            .ToList() ?? new List<Guid>();

        var testimonials = new List<TestimonialItemViewModel>();
        if (testimonialGuids.Count > 0)
        {
            var builder = new ContentItemQueryBuilder()
                .ForContentType(Testimonial.CONTENT_TYPE_NAME, query => query
                    .Where(where => where.WhereIn("ContentItemGUID", testimonialGuids))
                    .WithLinkedItems(1));   //pull the linked Assets photo

            var items = await contentQueryExecutor.GetMappedResult<Testimonial>(
                builder, new ContentQueryExecutionOptions { ForPreview = false });

            testimonials = testimonialGuids
                .Select(guid => items.FirstOrDefault(item =>
                    item.SystemFields.ContentItemGUID == guid))
                .Where(item => item is not null)
                .Select(item => new TestimonialItemViewModel
                {
                    Quote = item.Quote,
                    StudentName = item.StudentName,
                    FieldOfStudy = item.FieldOfStudy,
                    ImageUrl = item.Photo?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty
                })
                .ToList();
        }

        return View("~/Components/Widgets/Testimonial/_TestimonialWidget.cshtml",
            new TestimonialWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                BodyText = properties.BodyText,
                Testimonials = testimonials
            });
    }
}
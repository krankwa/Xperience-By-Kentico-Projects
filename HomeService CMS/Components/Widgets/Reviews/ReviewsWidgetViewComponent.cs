using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: ReviewsWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ReviewsWidgetViewComponent),
    name: "Reviews carousel",
    propertiesType: typeof(ReviewsWidgetProperties),
    Description = "Testimonial carousel fed from the Content hub.",
    IconClass = "icon-bubble")]

namespace HomePro;

public class ReviewsWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.ReviewsWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;
    public ReviewsWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(ReviewsWidgetProperties properties)
    {
        var builder = new ContentItemQueryBuilder()
            .ForContentType(Testimonial.CONTENT_TYPE_NAME, query =>
            {
                query.WithLinkedItems(1);   // platform logo + avatar
            });

        var testimonials = await contentQueryExecutor.GetMappedResult<Testimonial>(
            builder,
            new ContentQueryExecutionOptions { ForPreview = false });

        var model = new ReviewsWidgetViewModel
        {
            Heading = properties.Heading,
            Testimonials = testimonials
                .InEditorPickedOrder(
                    properties.Testimonials,
                    testimonial => testimonial.SystemFields.ContentItemGUID)
                .Select(testimonial => new TestimonialViewModel
                {
                    PlatformLogoUrl = testimonial.PlatformLogo?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
                    Quote = testimonial.Quote,
                    AuthorName = testimonial.AuthorName,
                    AuthorAvatarUrl = testimonial.AuthorAvatar?.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty,
                    Rating = testimonial.Rating
                })
                .ToList()
        };

        return View("~/Components/Widgets/Reviews/_ReviewsWidget.cshtml", model);
    }
}
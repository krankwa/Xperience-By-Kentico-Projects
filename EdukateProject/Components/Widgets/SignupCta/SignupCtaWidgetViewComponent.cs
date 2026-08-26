using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Edukate;
using Kentico.PageBuilder.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

[assembly: RegisterWidget(
    identifier: SignupCtaWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(SignupCtaWidgetViewComponent),
    name: "Signup CTA",
    propertiesType: typeof(SignupCtaWidgetProperties),
    Description = "\"30% Off\" signup band posting to the SignUpForm via SignUpFormController.",
    IconClass = "icon-form")]

namespace Edukate;

public class SignupCtaWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.SignupCtaWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;
    private readonly IWebsiteChannelContext channelContext;

    public SignupCtaWidgetViewComponent(
        IContentQueryExecutor contentQueryExecutor,
        IWebsiteChannelContext channelContext)
    {
        this.contentQueryExecutor = contentQueryExecutor;
        this.channelContext = channelContext;
    }

    public async Task<IViewComponentResult> InvokeAsync(SignupCtaWidgetProperties properties)
    {
        var builder = new ContentItemQueryBuilder()
            .ForContentType(CoursePage.CONTENT_TYPE_NAME, query => query
                .ForWebsite(channelContext.WebsiteChannelName));

        var courses = await contentQueryExecutor.GetMappedWebPageResult<CoursePage>(
            builder,
            new ContentQueryExecutionOptions { ForPreview = channelContext.IsPreview });

        //signUpFormController sets this after a successful submit-and-redirect
        var successMessage = TempData["SignupSuccess"] as string ?? string.Empty;

        return View("~/Components/Widgets/SignupCta/_SignupCtaWidget.cshtml",
            new SignupCtaWidgetViewModel
            {
                Heading = properties.Heading,
                ButtonText = properties.ButtonText,
                CourseTitles = courses.Select(course => course.CourseTitle).ToList(),
                SuccessMessage = successMessage
            });
    }
}
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using UniNews;

[assembly: RegisterWidget(
    identifier: ContactFormWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ContactFormWidgetViewComponent),
    name: "Contact form (custom)",
    propertiesType: typeof(ContactFormWidgetProperties),
    Description = "UniNews-styled contact form that posts to ContactFormController.",
    IconClass = "icon-envelope")]

namespace UniNews;

public class ContactFormWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "UniNews.ContactFormWidget";

    public IViewComponentResult Invoke(ContactFormWidgetProperties properties)
    {
        //contactFormController sets this in TempData after a successful submit and redirect.
        var successMessage = TempData["ContactSuccess"] as string ?? string.Empty;

        return View("~/Components/Widgets/ContactForm/_ContactFormWidget.cshtml",
            new ContactFormWidgetViewModel
            {
                Heading = properties.Heading,
                IntroText = properties.IntroText,
                SuccessMessage = successMessage
            });
    }
}
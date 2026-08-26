using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using Edukate;

[assembly: RegisterWidget(
    identifier: ContactFormWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ContactFormWidgetViewComponent),
    name: "Contact form (custom)",
    propertiesType: typeof(ContactFormWidgetProperties),
    Description = "Edukate-styled contact form posting to ContactFormController.",
    IconClass = "icon-envelope")]

namespace Edukate;

public class ContactFormWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.ContactFormWidget";

    public IViewComponentResult Invoke(ContactFormWidgetProperties properties)
    {
        //contactFormController sets this in TempData after a successful submit-and-redirect
        var successMessage = TempData["ContactSuccess"] as string ?? string.Empty;

        return View("~/Components/Widgets/ContactForm/_ContactFormWidget.cshtml",
            new ContactFormWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                SuccessMessage = successMessage
            });
    }
}
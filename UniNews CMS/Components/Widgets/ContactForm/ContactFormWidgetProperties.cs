using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace UniNews;

public class ContactFormWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Contact Us";

    [TextAreaComponent(Label = "Intro text", Order = 2)]
    public string IntroText { get; set; } =
        "Have a news tip, question, or feedback? We'd love to hear from you.";
}
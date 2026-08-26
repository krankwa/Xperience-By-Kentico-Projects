using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class ContactFormWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Need Help?";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "Send Us A Message";
}
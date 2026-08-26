using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class SignupCtaWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "30% Off For New Students";

    [TextInputComponent(Label = "Button text", Order = 2)]
    public string ButtonText { get; set; } = "Sign Up Now";
}
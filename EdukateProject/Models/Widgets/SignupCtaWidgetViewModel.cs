using System.Collections.Generic;

namespace Edukate;
public class SignupCtaWidgetViewModel
{
    public string Heading {  get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public List<string> CourseTitles { get; set; } = new();
    public string SuccessMessage { get; set; } = string.Empty;
}
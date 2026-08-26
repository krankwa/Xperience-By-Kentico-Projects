using System.Collections.Generic;

namespace HomePro;

public class ProfessionalServicesWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
    public string NoteText { get; set; } = string.Empty;
    public string NotePhone { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
}
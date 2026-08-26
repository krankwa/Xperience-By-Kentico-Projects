using System.Collections.Generic;

namespace HomePro;

public class ServiceCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconSvgMarkup { get; set; } = string.Empty;
}

public class ServicesWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string Lead { get; set; } = string.Empty;
    public string CtaTitle { get; set; } = string.Empty;
    public string CtaText { get; set; } = string.Empty;
    public string CtaButtonText { get; set; } = string.Empty;
    public string CtaButtonUrl { get; set; } = string.Empty;
    public List<ServiceCardViewModel> Cards { get; set; } = new();
}
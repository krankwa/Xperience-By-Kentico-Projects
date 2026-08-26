using System.Collections.Generic;

namespace HomePro;

public class FeatureCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconSvgMarkup { get; set; } = string.Empty;
}

public class FeaturedWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string Lead { get; set; } = string.Empty;
    public List<FeatureCardViewModel> Cards { get; set; } = new();
}
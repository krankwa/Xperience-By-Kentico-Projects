using System.Collections.Generic;

namespace Edukate;

public class FeatureItemViewModel
{
    public string IconClass { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string ColorClass { get; set; } = "bg-primary";
}

public class FeatureSectionWidgetViewModel
{
    public string EyebrowText { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<FeatureItemViewModel> FeatureItems { get; set; } = new();
}
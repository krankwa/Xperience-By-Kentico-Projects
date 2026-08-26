using System.Collections.Generic;

namespace Edukate;

public class StatItemViewModel
{
    public int Value { get; set; }
    public string Label { get; set; } = string.Empty;
    public string ColorClass { get; set; } = string.Empty;
}

public class AboutSectionWidgetViewModel
{
    public string EyebrowText { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<StatItemViewModel> Stats { get; set; } = new();
}
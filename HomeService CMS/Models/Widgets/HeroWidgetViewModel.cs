using System.Collections.Generic;

namespace HomePro;

public class HighlightItemViewModel
{
    public string Label { get; set; } = string.Empty;
    public string IconSvgMarkup { get; set; } = string.Empty;
}

public class HeroWidgetViewModel
{
    public string Tagline { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public string LeftImageUrl { get; set; } = string.Empty;
    public string RightImageUrl { get; set; } = string.Empty;
    public List<string> SellingPoints { get; set; } = new();
    public List<HighlightItemViewModel> Highlights { get; set; } = new();
}
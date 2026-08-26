using System.Collections.Generic;

namespace Edukate;

public class HeroBannerWidgetViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;   //empty = CSS default background
    public List<string> Categories { get; set; } = new();
}
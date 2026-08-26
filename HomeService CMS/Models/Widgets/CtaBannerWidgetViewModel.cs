using System.Collections.Generic;

namespace HomePro;

public class CtaBannerWidgetViewModel
{
    public string Title { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> SellingPoints { get; set; } = new();
}
using System;
using System.Collections.Generic;

namespace UniNews;

public class NewsItemViewModel
{
    public Guid ContentItemGuid { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

public class LatestNewsSectionWidgetViewModel
{
    public string Title { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public List<NewsItemViewModel> NewsItems { get; set; } = new();
}

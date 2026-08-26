using System.Collections.Generic;

namespace HomePro;

public class BlogCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}

public class BlogSectionWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string Lead { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public List<BlogCardViewModel> Posts { get; set; } = new();
}
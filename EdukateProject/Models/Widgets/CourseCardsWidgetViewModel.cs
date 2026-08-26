using System.Collections.Generic;

namespace Edukate;

public class CourseCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = "#";
}

public class CourseCardsWidgetViewModel
{
    public string EyebrowText { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string DisplayMode { get; set; } = "carousel";
    public List<CourseCardViewModel> Courses { get; set; } = new();
    public string ActiveCategory { get; set; } = string.Empty;
    public string ActiveDuration { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
}
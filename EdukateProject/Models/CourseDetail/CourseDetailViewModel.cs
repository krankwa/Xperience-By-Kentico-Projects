using System.Collections.Generic;

namespace Edukate;

public class CourseDetailViewModel
{
    public string CourseTitle { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> DescriptionParagraphs { get; set; } = new();
}
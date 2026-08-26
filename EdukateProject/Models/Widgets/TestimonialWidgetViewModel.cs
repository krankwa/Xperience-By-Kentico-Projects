using System.Collections.Generic;

namespace Edukate;

public class TestimonialItemViewModel
{
    public string Quote { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

public class TestimonialWidgetViewModel
{
    public string EyebrowText { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
    public List<TestimonialItemViewModel> Testimonials { get; set; } = new();
}
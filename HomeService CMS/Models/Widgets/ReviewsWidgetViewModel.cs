using System.Collections.Generic;

namespace HomePro;

public class TestimonialViewModel
{
    public string PlatformLogoUrl { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorAvatarUrl { get; set; } = string.Empty;
    public int Rating { get; set; }
}

public class ReviewsWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public List<TestimonialViewModel> Testimonials { get; set; } = new();
}
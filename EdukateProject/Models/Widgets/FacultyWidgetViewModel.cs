using System.Collections.Generic;

namespace Edukate;

public class FacultyMemberViewModel
{
    public string ImageUrl { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string TwitterUrl { get; set; } = "#";
    public string FacebookUrl { get; set; } = "#";
    public string LinkedInUrl { get; set; } = "#";
    public string InstagramUrl { get; set; } = "#";
    public string YoutubeUrl { get; set; } = "#";
}

public class FacultyWidgetViewModel
{
    public string EyebrowText { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public List<FacultyMemberViewModel> Members { get; set; } = new();
}
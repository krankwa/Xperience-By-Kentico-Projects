using System.Collections.Generic;

namespace Edukate;

public class FooterViewModel
{
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TwitterUrl { get; set; } = "#";
    public string FacebookUrl { get; set; } = "#";
    public string LinkedInUrl { get; set; } = "#";
    public string InstagramUrl { get; set; } = "#";
    public List<string> CourseCategories { get; set; } = new();
    public List<NavigationItemViewModel> QuickLinks { get; set; } = new();
}
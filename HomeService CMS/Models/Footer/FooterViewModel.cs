using System.Collections.Generic;

namespace HomePro;

public class SocialLinkViewModel
{
    public string Platform { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string IconSvgMarkup { get; set; } = string.Empty;
}

public class FooterViewModel
{
    public List<NavigationItemViewModel> CompanyLinks { get; set; } = new();
    public List<SocialLinkViewModel> SocialLinks { get; set; } = new();
    public string NewsletterSuccess { get; set; } = string.Empty;
}
using System.Collections.Generic;

namespace HomePro;

public class FAQEntryViewModel
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

public class FAQWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string HelpText { get; set; } = string.Empty;
    public string HelpLinkText { get; set; } = string.Empty;
    public string HelpLinkUrl { get; set; } = string.Empty;
    public List<FAQEntryViewModel> Entries { get; set; } = new();
}
using System.Collections.Generic;

namespace Edukate;

public class PageHeaderViewModel
{
    public string Title { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
    public List<string> Durations { get; set; } = new();
    public string ActiveCategory { get; set; } = string.Empty;
    public string ActiveDuration { get; set; } = string.Empty;
}
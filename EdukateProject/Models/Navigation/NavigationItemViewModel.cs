using System.Collections.Generic;

namespace Edukate;

public class NavigationItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = "#";
    public List<NavigationItemViewModel> Children { get; set; } = new();
    public bool HasChildren => Children.Count > 0;
}
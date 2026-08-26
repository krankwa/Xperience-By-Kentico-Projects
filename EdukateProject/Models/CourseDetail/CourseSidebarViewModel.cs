using System.Collections.Generic;

namespace Edukate;

public class CategoryCountViewModel
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CourseSidebarViewModel
{
    public string Instructor { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public int Lectures { get; set; }
    public string Duration { get; set; } = string.Empty;
    public string SkillLevel { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public List<CategoryCountViewModel> Categories { get; set; } = new();
}
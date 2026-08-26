using System.Collections.Generic;

namespace HomePro;

public class ProcessStepViewModel
{
    public int StepNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class HowItWorksWidgetViewModel
{
    public string Heading { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public List<ProcessStepViewModel> Steps { get; set; } = new();
}
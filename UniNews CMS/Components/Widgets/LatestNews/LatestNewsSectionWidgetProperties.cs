using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace UniNews;

public class LatestNewsSectionWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Section title", Order = 1)]
    public string Title { get; set; } = "Latest News";

    [NumberInputComponent(Label = "Number of articles (Top N)", Order = 2)]
    public int TopN { get; set; } = 6;

    [NumberInputComponent(Label = "Skip first Number of articles)", Order = 3)]
    public int SkipFirst { get; set; } = 0;


    [TextInputComponent(Label = "Button text", Order = 3)]
    public string ButtonText { get; set; } = "View all news";

    [TextInputComponent(Label = "Button target URL", Order = 4)]
    public string ButtonUrl { get; set; } = "/news";
}



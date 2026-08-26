using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class BlogSectionWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Explore Insights in Our Blog";

    [TextAreaComponent(Label = "Lead text", Order = 2)]
    public string Lead { get; set; } =
        "Find lots of insights and information on our blog. Explore, learn, and get inspired today.";

    [NumberInputComponent(Label = "Number of posts", Order = 3)]
    public int TopN { get; set; } = 3;

    [TextInputComponent(Label = "Button text", Order = 4)]
    public string ButtonText { get; set; } = "View More";

    [TextInputComponent(Label = "Button URL", Order = 5)]
    public string ButtonUrl { get; set; } = "/blog";
}
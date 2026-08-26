using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class CourseCardsWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Our Courses";

    [TextInputComponent(Label = "Section title", Order = 2)]
    public string Title { get; set; } = "Checkout New Releases Of Our Courses";

    [DropDownComponent(Label = "Display mode (carousel / grid / related / recent)",
        Options = "carousel\r\ngrid\r\nrelated\r\nrecent", Order = 3)]
    public string DisplayMode { get; set; } = "carousel";

    [NumberInputComponent(Label = "Number of courses (Top N — carousel/related/recent only)", Order = 4)]
    public int TopN { get; set; } = 6;
    [NumberInputComponent(Label = "Page size", Order = 5)]
    public int PageSize { get; set; } = 10;
}
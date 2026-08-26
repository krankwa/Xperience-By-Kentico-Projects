using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace UniNews;

public class HeroBannerWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Welcome to UniNews";

    [TextInputComponent(Label = "Title", Order = 2)]
    public string Title { get; set; } = "Your Campus. Your Stories.";

    [TextAreaComponent(Label = "Subtitle", Order = 3)]
    public string Subtitle { get; set; } =
        "Stay informed with the latest news, events, and updates from across the university community.";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Background image (optional — falls back to the theme default)",
        MaximumItems = 1, Order = 4)]
    public IEnumerable<ContentItemReference> BackgroundImage { get; set; }
        = new List<ContentItemReference>();
}
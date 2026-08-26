using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class HeroBannerWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Title", Order = 1)]
    public string Title { get; set; } = "Learn From Home";

    [TextInputComponent(Label = "Subtitle", Order = 2)]
    public string Subtitle { get; set; } = "Education Courses";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Background image (optional — falls back to the theme default)",
        MaximumItems = 1, Order = 3)]
    public IEnumerable<ContentItemReference> BackgroundImage { get; set; }
        = new List<ContentItemReference>();
}
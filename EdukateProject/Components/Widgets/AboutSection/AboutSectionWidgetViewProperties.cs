using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class AboutSectionWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "About Us";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "First Choice For Online Education Anywhere";

    [TextAreaComponent(Label = "Body text", Order = 3)]
    public string BodyText { get; set; } = string.Empty;

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Image", MaximumItems = 1, Order = 4)]
    public IEnumerable<ContentItemReference> Image { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(StatItem.CONTENT_TYPE_NAME,
        Label = "Fun-fact counters", Order = 5)]
    public IEnumerable<ContentItemReference> Stats { get; set; }
        = new List<ContentItemReference>();
}
using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class FeatureSectionWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Why Choose Us?";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "Why You Should Start Learning with Us?";

    [TextAreaComponent(Label = "Body text", Order = 3)]
    public string BodyText { get; set; } = string.Empty;

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Image", MaximumItems = 1, Order = 4)]
    public IEnumerable<ContentItemReference> Image { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(FeatureItem.CONTENT_TYPE_NAME,
        Label = "Feature items", Order = 5)]
    public IEnumerable<ContentItemReference> FeatureItems { get; set; }
        = new List<ContentItemReference>();
}
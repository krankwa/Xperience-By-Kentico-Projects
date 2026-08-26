using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class TestimonialWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Testimonial";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "What Say Our Students";

    [TextAreaComponent(Label = "Body text", Order = 3)]
    public string BodyText { get; set; } = string.Empty;

    [ContentItemSelectorComponent(Testimonial.CONTENT_TYPE_NAME,
        Label = "Testimonials", Order = 4)]
    public IEnumerable<ContentItemReference> Testimonials { get; set; }
        = new List<ContentItemReference>();
}
using CMS.ContentEngine;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;
using System.Collections.Generic;

namespace HomePro;

public class ReviewsWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Here our original reviews from trusted platform";

    [ContentItemSelectorComponent(Testimonial.CONTENT_TYPE_NAME,
        Label = "Testimonials", Order = 3)]
    public IEnumerable<ContentItemReference> Testimonials { get; set; }
        = new List<ContentItemReference>();
}
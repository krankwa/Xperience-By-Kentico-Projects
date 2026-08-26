using CMS.ContentEngine;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;
using System.Collections;
using System.Collections.Generic;

namespace HomePro;

public class FeaturedWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Fast, Friendly, and Satisfaction Guarantee";

    [TextAreaComponent(Label = "Lead text", Order = 2)]
    public string Lead { get; set; } =
        "No matter how big or small your work is, whether it's for the interior or exterior of your home, we are ready to serve and help you solve your home problems.";

    [ContentItemSelectorComponent(Feature.CONTENT_TYPE_NAME, Label = "Feature cards", Order = 3)]
    public IEnumerable<ContentItemReference> Features { get; set; } = new List<ContentItemReference>();
}
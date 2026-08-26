using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class HowItWorksWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "How HomePro works?";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Image", MaximumItems = 1, Order = 2)]
    public IEnumerable<ContentItemReference> Image { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(ProcessStep.CONTENT_TYPE_NAME,
        Label = "Steps", Order = 3)]
    public IEnumerable<ContentItemReference> ProcessSteps { get; set; }
        = new List<ContentItemReference>();
}
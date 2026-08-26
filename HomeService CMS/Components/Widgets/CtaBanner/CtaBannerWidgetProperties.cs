using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class CtaBannerWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Title", Order = 1)]
    public string Title { get; set; } = "Already to improve or repair your home? Let's Talk!";

    [TextInputComponent(Label = "Button text", Order = 2)]
    public string ButtonText { get; set; } = "Call Us Now";

    [TextInputComponent(Label = "Button URL", Order = 3)]
    public string ButtonUrl { get; set; } = "tel:+18886175894";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Image", MaximumItems = 1, Order = 4)]
    public IEnumerable<ContentItemReference> Image { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(SellingPoint.CONTENT_TYPE_NAME,
        Label = "Selling points", Order = 5)]
    public IEnumerable<ContentItemReference> SellingPoints { get; set; }
        = new List<ContentItemReference>();
}
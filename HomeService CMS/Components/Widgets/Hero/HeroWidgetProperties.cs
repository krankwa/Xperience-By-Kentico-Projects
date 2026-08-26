using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class HeroWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Tagline words", Order = 1)]
    public string Tagline { get; set; } = "Maintenances • Repairs • Improvements";

    [TextInputComponent(Label = "Title", Order = 2)]
    public string Title { get; set; } = "Need improvement or repair your home? we can help!";

    [TextInputComponent(Label = "Button text", Order = 3)]
    public string ButtonText { get; set; } = "Call Us Now";

    [TextInputComponent(Label = "Button URL", Order = 4)]
    public string ButtonUrl { get; set; } = "tel:+18005550100";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Left photo", MaximumItems = 1, Order = 5)]
    public IEnumerable<ContentItemReference> LeftImage { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Right photo", MaximumItems = 1, Order = 6)]
    public IEnumerable<ContentItemReference> RightImage { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(SellingPoint.CONTENT_TYPE_NAME,
        Label = "Selling points", Order = 7)]
    public IEnumerable<ContentItemReference> SellingPoints { get; set; }
        = new List<ContentItemReference>();

    [ContentItemSelectorComponent(Highlight.CONTENT_TYPE_NAME,
        Label = "Highlights", Order = 8)]
    public IEnumerable<ContentItemReference> Highlights { get; set; }
        = new List<ContentItemReference>();
}
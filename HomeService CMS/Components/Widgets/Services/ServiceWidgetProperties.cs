using CMS.ContentEngine;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;
using System.Collections.Generic;

namespace HomePro;

public class ServicesWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Our Services";

    [TextAreaComponent(Label = "Lead text", Order = 2)]
    public string Lead { get; set; } =
        "You have problems with leaking pipes, broken tiles, lost keys or want to tidy up the trees around you, of course you need our help!";

    [TextInputComponent(Label = "CTA card title", Order = 3)]
    public string CtaTitle { get; set; } = "More service?";

    [TextAreaComponent(Label = "CTA card text", Order = 4)]
    public string CtaText { get; set; } = "You can tell us what you need and we can help!";

    [TextInputComponent(Label = "CTA button text", Order = 5)]
    public string CtaButtonText { get; set; } = "Call Us Now";

    [TextInputComponent(Label = "CTA button URL", Order = 6)]
    public string CtaButtonUrl { get; set; } = "tel:+18886175894";

    [ContentItemSelectorComponent(Service.CONTENT_TYPE_NAME,
        Label = "Service cards", Order = 7)]
    public IEnumerable<ContentItemReference> Services { get; set; }
        = new List<ContentItemReference>();
}
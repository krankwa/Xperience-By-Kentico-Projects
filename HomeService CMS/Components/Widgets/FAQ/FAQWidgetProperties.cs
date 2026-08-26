using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class FAQWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Frequently Asked Questions";

    [TextInputComponent(Label = "Help text", Order = 2)]
    public string HelpText { get; set; } = "Still need help?";

    [TextInputComponent(Label = "Help link text", Order = 3)]
    public string HelpLinkText { get; set; } = "Get Help Now";

    [TextInputComponent(Label = "Help link URL", Order = 4)]
    public string HelpLinkUrl { get; set; } = "/contact";

    [ContentItemSelectorComponent(FAQItem.CONTENT_TYPE_NAME,
        Label = "Questions", Order = 5)]
    public IEnumerable<ContentItemReference> FAQItems { get; set; }
        = new List<ContentItemReference>();
}
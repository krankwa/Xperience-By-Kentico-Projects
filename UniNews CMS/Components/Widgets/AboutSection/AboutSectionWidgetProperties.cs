using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace UniNews;

public class AboutSectionWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "About UniNews";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "Telling the Stories That Matter";

    [TextAreaComponent(Label = "Body (first paragraph)", Order = 3)]
    public string BodyParagraph1 { get; set; } =
        "UniNews is the university's independent student-run news publication. Founded in 2005, " +
        "we cover everything from ground-breaking research and student life to campus policy and " +
        "community events — all reported, written, and edited by students like you.";

    [TextAreaComponent(Label = "Body (second paragraph)", Order = 4)]
    public string BodyParagraph2 { get; set; } =
        "Our mission is to inform, engage, and inspire the university community through " +
        "honest, accurate, and compelling journalism.";

    [TextInputComponent(Label = "Button text", Order = 5)]
    public string ButtonText { get; set; } = "Learn More";

    [TextInputComponent(Label = "Button target URL", Order = 6)]
    public string ButtonUrl { get; set; } = "/about";

    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME,
        Label = "Image (optional — falls back to a placeholder)",
        MaximumItems = 1, Order = 7)]
    public IEnumerable<ContentItemReference> Image { get; set; }
        = new List<ContentItemReference>();
}
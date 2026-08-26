using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace HomePro;

public class ProfessionalServicesWidgetProperties : IWidgetProperties
{
    //text input
    [TextInputComponent(Label = "Heading", Order = 1)]
    public string Heading { get; set; } = "Professional for your home services";
    //text area
    [TextAreaComponent(Label = "Body text", Order = 2)]
    public string BodyText { get; set; } =
        "You need help for home care? We are home care professionals focused in the US region. We provide several services that support home services";
    //text area
    [TextAreaComponent(Label = "Note text", Order = 3)]
    public string NoteText { get; set; } =
        "We already 24 hours fast services to help you. You can contact us at";
    //text input
    [TextInputComponent(Label = "Note phone number", Order = 4)]
    public string NotePhone { get; set; } = "(888) 617-5894";
    //Item selector image asset
    [ContentItemSelectorComponent(Assets.CONTENT_TYPE_NAME, Label = "Image", MaximumItems = 1, Order = 5)]
    public IEnumerable<ContentItemReference> Image { get; set; } = new List<ContentItemReference>();
    [ContentItemSelectorComponent(ServiceFeature.CONTENT_TYPE_NAME,
        Label = "Checklist features", Order = 6)]
    public IEnumerable<ContentItemReference> ServiceFeatures { get; set; } = new List<ContentItemReference>();
}
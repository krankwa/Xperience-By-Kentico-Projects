using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class ContactInfoWidgetProperties : IWidgetProperties
{
    [ContentItemSelectorComponent(Edukate.ContactInfo.CONTENT_TYPE_NAME,
        Label = "Contact info item", MaximumItems = 1, Order = 1)]
    public IEnumerable<ContentItemReference> ContactInfo { get; set; }
        = new List<ContentItemReference>();
}
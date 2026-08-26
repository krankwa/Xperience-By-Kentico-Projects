using System.Collections.Generic;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Edukate;

public class FacultyWidgetProperties : IWidgetProperties
{
    [TextInputComponent(Label = "Eyebrow text", Order = 1)]
    public string EyebrowText { get; set; } = "Instructors";

    [TextInputComponent(Label = "Heading", Order = 2)]
    public string Heading { get; set; } = "Meet Our Instructors";

    [ContentItemSelectorComponent(FacultyMember.CONTENT_TYPE_NAME,
        Label = "Faculty members", Order = 3)]
    public IEnumerable<ContentItemReference> Members { get; set; }
        = new List<ContentItemReference>();
}
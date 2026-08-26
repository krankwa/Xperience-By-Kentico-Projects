using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using Edukate;

[assembly: RegisterWidget(
    identifier: ContactInfoWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ContactInfoWidgetViewComponent),
    name: "Contact info blocks",
    propertiesType: typeof(ContactInfoWidgetProperties),
    Description = "Location / phone / email icon blocks from a Contact Info item.",
    IconClass = "icon-map-marker")]

namespace Edukate;

public class ContactInfoWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "Edukate.ContactInfoWidget";

    private readonly IContentRetriever contentRetriever;

    public ContactInfoWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(ContactInfoWidgetProperties properties)
    {
        var contactInfoGuid = properties.ContactInfo?
            .Select(reference => reference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        ContactInfo contactInfo = null;
        if (contactInfoGuid != Guid.Empty)
        {
            var items = await contentRetriever.RetrieveContentByGuids<ContactInfo>(
                new[] { contactInfoGuid });
            contactInfo = items.FirstOrDefault();
        }

        return View("~/Components/Widgets/ContactInfo/_ContactInfoWidget.cshtml",
            new ContactInfoWidgetViewModel
            {
                Address = contactInfo?.Address ?? string.Empty,
                Phone = contactInfo?.Phone ?? string.Empty,
                Email = contactInfo?.Email ?? string.Empty
            });
    }
}
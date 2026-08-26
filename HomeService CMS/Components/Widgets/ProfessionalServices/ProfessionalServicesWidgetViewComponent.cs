using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: ProfessionalServicesWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ProfessionalServicesWidgetViewComponent),
    name: "Professional services",
    propertiesType: typeof(ProfessionalServicesWidgetProperties),
    Description = "Two-column intro: heading, body, checklist, note pill and image.",
    IconClass = "icon-cogwheel")]

namespace HomePro;

public class ProfessionalServicesWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.ProfessionalServicesWidget";

    private readonly IContentRetriever contentRetriever;

    public ProfessionalServicesWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(
        ProfessionalServicesWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        var imageGuid = properties.Image?
            .Select(reference => reference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (imageGuid != Guid.Empty)
        {
            var imageAssets = await contentRetriever.RetrieveContentByGuids<Assets>(new[] { imageGuid });
            imageUrl = imageAssets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        var allServiceFeatures = await contentRetriever.RetrieveContent<ServiceFeature>();

        
        var model = new ProfessionalServicesWidgetViewModel
            {
                Heading = properties.Heading,
                BodyText = properties.BodyText,
                NoteText = properties.NoteText,
                NotePhone = properties.NotePhone,
                ImageUrl = imageUrl,
                Features = allServiceFeatures
                    .InEditorPickedOrder(
                        properties.ServiceFeatures,
                        serviceFeature => serviceFeature.SystemFields.ContentItemGUID)
                    .Select(serviceFeature => serviceFeature.Label)
                    .ToList()
            };
        return View("~/Components/Widgets/ProfessionalServices/_ProfessionalServicesWidget.cshtml", model);
    }

}
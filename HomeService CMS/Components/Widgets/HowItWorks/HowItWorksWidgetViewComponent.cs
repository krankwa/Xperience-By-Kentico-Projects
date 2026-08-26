using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: HowItWorksWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(HowItWorksWidgetViewComponent),
    name: "How it works",
    propertiesType: typeof(HowItWorksWidgetProperties),
    Description = "Image beside the numbered process steps.",
    IconClass = "icon-list-numbers")]

namespace HomePro;

public class HowItWorksWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.HowItWorksWidget";

    private readonly IContentRetriever contentRetriever;

    public HowItWorksWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }
    public async Task<IViewComponentResult> InvokeAsync(HowItWorksWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        var imageGuid = properties.Image?
            .Select(reference => reference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (imageGuid != Guid.Empty)
        {
            var imageAssets = await contentRetriever.RetrieveContentByGuids<Assets>(
                new[] { imageGuid });
            imageUrl = imageAssets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        var allProcessSteps = await contentRetriever.RetrieveContent<ProcessStep>();

        
            var model = new HowItWorksWidgetViewModel
            {
                Heading = properties.Heading,
                ImageUrl = imageUrl,
                Steps = allProcessSteps
                    .InEditorPickedOrder(
                        properties.ProcessSteps,
                        processStep => processStep.SystemFields.ContentItemGUID)
                    .Select(processStep => new ProcessStepViewModel
                    {
                        StepNumber = processStep.StepNumber,
                        Title = processStep.Title,
                        Description = processStep.Description
                    })
                    .ToList()
            };
        return View("~/Components/Widgets/HowItWorks/_HowItWorksWidget.cshtml", model);
    }
}
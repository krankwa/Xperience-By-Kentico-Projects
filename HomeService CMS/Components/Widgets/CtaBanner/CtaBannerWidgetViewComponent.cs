using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: CtaBannerWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(CtaBannerWidgetViewComponent),
    name: "CTA banner",
    propertiesType: typeof(CtaBannerWidgetProperties),
    Description = "Navy call-to-action panel with selling points and phone button.",
    IconClass = "icon-megaphone")]

namespace HomePro;

public class CtaBannerWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.CtaBannerWidget";

    private readonly IContentRetriever contentRetriever;

    public CtaBannerWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(CtaBannerWidgetProperties properties)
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

        var allSellingPoints = await contentRetriever.RetrieveContent<SellingPoint>();

        var model = new CtaBannerWidgetViewModel
        {
            Title = properties.Title,
            ButtonText = properties.ButtonText,
            ButtonUrl = properties.ButtonUrl,
            ImageUrl = imageUrl,
            SellingPoints = allSellingPoints
                    .InEditorPickedOrder(
                        properties.SellingPoints,
                        sellingPoint => sellingPoint.SystemFields.ContentItemGUID)
                    .Select(sellingPoint => sellingPoint.Label)
                    .ToList()
        };
        return View("~/Components/Widgets/CtaBanner/_CtaBannerWidget.cshtml", model);
    }
}
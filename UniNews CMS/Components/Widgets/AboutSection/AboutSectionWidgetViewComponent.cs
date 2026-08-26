using System;
using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using UniNews;

[assembly: RegisterWidget(
    identifier: AboutSectionWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(AboutSectionWidgetViewComponent),
    name: "About section",
    propertiesType: typeof(AboutSectionWidgetProperties),
    Description = "Two-column 'about' stripe: image left, heading + text + button right.",
    IconClass = "icon-paragraph")]

namespace UniNews;

public class AboutSectionWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "UniNews.AboutSectionWidget";

    private readonly IContentRetriever contentRetriever;

    public AboutSectionWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(AboutSectionWidgetProperties properties)
    {
        var imageUrl = string.Empty;

        var imageGuid = properties.Image?
            .Select(imageReference => imageReference.Identifier)
            .FirstOrDefault() ?? Guid.Empty;

        if (imageGuid != Guid.Empty)
        {
            var assets = await contentRetriever.RetrieveContentByGuids<Assets>(
                new[] { imageGuid });
            imageUrl = assets.FirstOrDefault()?.AssetsFile?.Url ?? string.Empty;
        }

        return View("~/Components/Widgets/AboutSection/_AboutSectionWidget.cshtml",
            new AboutSectionWidgetViewModel
            {
                EyebrowText = properties.EyebrowText,
                Heading = properties.Heading,
                BodyParagraph1 = properties.BodyParagraph1,
                BodyParagraph2 = properties.BodyParagraph2,
                ButtonText = properties.ButtonText,
                ButtonUrl = properties.ButtonUrl,
                ImageUrl = imageUrl
            });
    }
}
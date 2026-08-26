using System.Linq;
using System.Threading.Tasks;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: FAQWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(FAQWidgetViewComponent),
    name: "FAQ accordion",
    propertiesType: typeof(FAQWidgetProperties),
    Description = "Frequently asked questions rendered as an accordion.",
    IconClass = "icon-question-circle")]

namespace HomePro;

public class FAQWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.FAQWidget";

    private readonly IContentRetriever contentRetriever;

    public FAQWidgetViewComponent(IContentRetriever contentRetriever)
    {
        this.contentRetriever = contentRetriever;
    }

    public async Task<IViewComponentResult> InvokeAsync(FAQWidgetProperties properties)
    {
        var allFaqItems = await contentRetriever.RetrieveContent<FAQItem>();

        var model = new FAQWidgetViewModel
        {
            Heading = properties.Heading,
            HelpText = properties.HelpText,
            HelpLinkText = properties.HelpLinkText,
            HelpLinkUrl = properties.HelpLinkUrl,
            Entries = allFaqItems
                .InEditorPickedOrder(
                    properties.FAQItems,
                    faqItem => faqItem.SystemFields.ContentItemGUID)
                .Select(faqItem => new FAQEntryViewModel
                {
                    Question = faqItem.Question,
                    Answer = faqItem.Answer
                })
                .ToList()
        };

        return View("~/Components/Widgets/FAQ/_FAQWidget.cshtml", model);
    }
}
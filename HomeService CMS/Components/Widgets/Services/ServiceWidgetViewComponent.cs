using System.Linq;
using System.Threading.Tasks;

using CMS.ContentEngine;

using Kentico.PageBuilder.Web.Mvc;

using Microsoft.AspNetCore.Mvc;

using HomePro;

[assembly: RegisterWidget(
    identifier: ServicesWidgetViewComponent.IDENTIFIER,
    viewComponentType: typeof(ServicesWidgetViewComponent),
    name: "Services grid",
    propertiesType: typeof(ServicesWidgetProperties),
    Description = "Our Services card grid plus the sky CTA tile.",
    IconClass = "icon-squares")]

namespace HomePro;

public class ServicesWidgetViewComponent : ViewComponent
{
    public const string IDENTIFIER = "HomePro.ServiceWidget";

    private readonly IContentQueryExecutor contentQueryExecutor;

    public ServicesWidgetViewComponent(IContentQueryExecutor contentQueryExecutor)
    {
        this.contentQueryExecutor = contentQueryExecutor;
    }

    public async Task<IViewComponentResult> InvokeAsync(ServicesWidgetProperties properties)
    {
        var builder = new ContentItemQueryBuilder()
            .ForContentType(Service.CONTENT_TYPE_NAME);

        var allServices = await contentQueryExecutor.GetMappedResult<Service>(
            builder,
            new ContentQueryExecutionOptions { ForPreview = false });

        var model = new ServicesWidgetViewModel
        {
            Heading = properties.Heading,
            Lead = properties.Lead,
            CtaTitle = properties.CtaTitle,
            CtaText = properties.CtaText,
            CtaButtonText = properties.CtaButtonText,
            CtaButtonUrl = properties.CtaButtonUrl,
            Cards = allServices
                .InEditorPickedOrder(
                    properties.Services,
                    serviceItem => serviceItem.SystemFields.ContentItemGUID)
                .Select(serviceItem => new ServiceCardViewModel
                {
                    Title = serviceItem.Title,
                    Description = serviceItem.Description,
                    IconSvgMarkup = serviceItem.IconSvgMarkup ?? string.Empty
                })
                .ToList()
        };
        return View("~/Components/Widgets/Services/_ServicesWidget.cshtml", model);
    }
}
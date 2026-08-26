using CMS.Core;
using HomePro;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

[assembly: RegisterPageTemplate(
    identifier: "HomePro.ServicesPageTemplate",
    name: "HomePro Services template",
    customViewName: "~/Components/PageTemplates/Services/_ServicesPageTemplate.cshtml",
    ContentTypeNames = new[] { Services.CONTENT_TYPE_NAME })]
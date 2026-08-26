using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using HomePro;

[assembly: RegisterPageTemplate(
    identifier: "HomePro.AboutPageTemplate",
    name: "HomePro About template",
    customViewName: "~/Components/PageTemplates/About/_AboutPageTemplate.cshtml",
    ContentTypeNames = new[] { About.CONTENT_TYPE_NAME })]
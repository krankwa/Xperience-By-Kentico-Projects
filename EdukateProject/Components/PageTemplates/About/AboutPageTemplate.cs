using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.AboutPageTemplate",
    name: "Edukate About template",
    customViewName: "~/Components/PageTemplates/About/_AboutPageTemplate.cshtml",
    ContentTypeNames = new[] { About.CONTENT_TYPE_NAME },
    Description = "About page — inner-page header plus widget area.",
    IconClass = "icon-i-circle")]
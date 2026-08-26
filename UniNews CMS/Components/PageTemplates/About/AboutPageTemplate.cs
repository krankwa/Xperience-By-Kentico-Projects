using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using UniNews;   // generated content-type classes

[assembly: RegisterPageTemplate(
    identifier: "UniNews.AboutPageTemplate",
    name: "UniNews About template",
    customViewName: "~/Components/PageTemplates/About/_AboutPageTemplate.cshtml",
    ContentTypeNames = new[] { About.CONTENT_TYPE_NAME })]



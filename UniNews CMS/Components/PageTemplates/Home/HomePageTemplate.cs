using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using UniNews;   // generated content-type classes

[assembly: RegisterPageTemplate(
    identifier: "UniNews.HomePageTemplate",       //this is unique per template
    name: "UniNews Home template",
    customViewName: "~/Components/PageTemplates/Home/_HomePageTemplate.cshtml",
    ContentTypeNames = new[] { Home.CONTENT_TYPE_NAME })]
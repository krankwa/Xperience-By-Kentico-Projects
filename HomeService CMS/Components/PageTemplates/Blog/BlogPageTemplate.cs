using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using HomePro;

[assembly: RegisterPageTemplate(
    identifier: "HomePro.BlogPageTemplate",
    name: "HomePro Blog template",
    customViewName: "~/Components/PageTemplates/Blog/_BlogPageTemplate.cshtml",
    ContentTypeNames = new[] { Blog.CONTENT_TYPE_NAME })]
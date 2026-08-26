using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using HomePro;

[assembly: RegisterPageTemplate(
    identifier: "HomePro.BlogPostPageTemplate",
    name: "HomePro Blog post template",
    customViewName: "~/Components/PageTemplates/BlogPost/_BlogPostPageTemplate.cshtml",
    ContentTypeNames = new[] { BlogPost.CONTENT_TYPE_NAME })]
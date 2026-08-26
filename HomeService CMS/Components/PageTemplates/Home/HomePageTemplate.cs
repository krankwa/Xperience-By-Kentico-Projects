using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using HomePro;  

[assembly: RegisterPageTemplate(
       identifier: "HomePro.HomePageTemplate",
       name: "HomePro Home template",
       customViewName: "~/Components/PageTemplates/Home/_HomePageTemplate.cshtml",
       ContentTypeNames = new[] { Home.CONTENT_TYPE_NAME })]
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;   //generated content-type classes

[assembly: RegisterPageTemplate(
    identifier: "Edukate.HomePageTemplate",
    name: "Edukate Home template",
    customViewName: "~/Components/PageTemplates/Home/_HomePageTemplate.cshtml",
    ContentTypeNames = new[] { Home.CONTENT_TYPE_NAME },
    Description = "Home page — hero, about, features, courses, signup, instructors, testimonial, contact.",
    IconClass = "icon-home")]
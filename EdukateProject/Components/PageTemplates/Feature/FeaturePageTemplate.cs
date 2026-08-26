using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.FeaturePageTemplate",
    name: "Edukate Features template",
    customViewName: "~/Components/PageTemplates/Feature/_FeaturePageTemplate.cshtml",
    ContentTypeNames = new[] { Feature.CONTENT_TYPE_NAME },
    Description = "Features page — inner-page header plus widget area.",
    IconClass = "icon-star")]
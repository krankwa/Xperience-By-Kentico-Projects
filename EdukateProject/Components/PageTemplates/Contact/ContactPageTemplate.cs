using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.ContactPageTemplate",
    name: "Edukate Contact template",
    customViewName: "~/Components/PageTemplates/Contact/_ContactPageTemplate.cshtml",
    ContentTypeNames = new[] { Contact.CONTENT_TYPE_NAME },
    Description = "Contact page — inner-page header plus widget area.",
    IconClass = "icon-message")]
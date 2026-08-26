using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using HomePro;

[assembly: RegisterPageTemplate(
    identifier: "HomePro.ContactPageTemplate",
    name: "HomePro Contact template",
    customViewName: "~/Components/PageTemplates/Contact/_ContactPageTemplate.cshtml",
    ContentTypeNames = new[] { Contact.CONTENT_TYPE_NAME })]
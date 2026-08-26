using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.FacultyPageTemplate",
    name: "Edukate Instructors template",
    customViewName: "~/Components/PageTemplates/Faculty/_FacultyPageTemplate.cshtml",
    ContentTypeNames = new[] { Faculty.CONTENT_TYPE_NAME },
    Description = "Instructors page — inner-page header plus widget area.",
    IconClass = "icon-users")]
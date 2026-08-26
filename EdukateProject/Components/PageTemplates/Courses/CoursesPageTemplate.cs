using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.CoursesPageTemplate",
    name: "Edukate Courses template",
    customViewName: "~/Components/PageTemplates/Courses/_CoursesPageTemplate.cshtml",
    ContentTypeNames = new[] { Courses.CONTENT_TYPE_NAME },
    Description = "Course listing page — inner-page header plus widget area.",
    IconClass = "icon-l-grid-2")]
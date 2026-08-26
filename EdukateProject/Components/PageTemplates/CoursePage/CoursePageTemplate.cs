using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.CoursePageTemplate",
    name: "Edukate Course detail template",
    customViewName: "~/Components/PageTemplates/CoursePage/_CoursePageTemplate.cshtml",
    ContentTypeNames = new[] { CoursePage.CONTENT_TYPE_NAME },
    Description = "Course detail — body and features sidebar from page fields, related/recent widget areas.",
    IconClass = "icon-graduate-cap")]
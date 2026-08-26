using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Edukate;

[assembly: RegisterPageTemplate(
    identifier: "Edukate.TestimonialPageTemplate",
    name: "Edukate Testimonial template",
    customViewName: "~/Components/PageTemplates/TestimonialPage/_TestimonialPageTemplate.cshtml",
    ContentTypeNames = new[] { TestimonialPage.CONTENT_TYPE_NAME },
    Description = "Testimonial page — inner-page header plus widget area.",
    IconClass = "icon-bubble")]
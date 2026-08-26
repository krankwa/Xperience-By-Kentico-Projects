using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

using Edukate;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddKentico(features =>
{
    features.UsePageBuilder(new PageBuilderOptions
    {
        //content types
        ContentTypeNames = new[]
        {
            Home.CONTENT_TYPE_NAME,
            About.CONTENT_TYPE_NAME,
            Courses.CONTENT_TYPE_NAME,
            CoursePage.CONTENT_TYPE_NAME,
            Feature.CONTENT_TYPE_NAME,
            Faculty.CONTENT_TYPE_NAME,
            TestimonialPage.CONTENT_TYPE_NAME,
            Contact.CONTENT_TYPE_NAME
        }
    });
    //content-tree URLs for page content types
    features.UseWebPageRouting();   
});

builder.Services.AddAuthentication();
builder.Services.AddControllersWithViews();
builder.Services.AddEdukateServices();   

var app = builder.Build();
app.InitKentico();

app.UseStaticFiles();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseKentico();

app.Kentico().MapRoutes();

//form POST endpoints 
app.MapControllerRoute(
    name: "ContactForm",
    pattern: "contact-form/submit",
    defaults: new { controller = "ContactForm", action = "Submit" });

app.MapControllerRoute(
    name: "SignUpForm",
    pattern: "signup-form/submit",
    defaults: new { controller = "SignUpForm", action = "Submit" });

app.Run();
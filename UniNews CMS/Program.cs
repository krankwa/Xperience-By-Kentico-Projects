using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using UniNews;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddKentico(features =>
{
    features.UsePageBuilder(new PageBuilderOptions
    {
        //register generated page content types to enable Page Builder 
        ContentTypeNames = new[]
        {
            Home.CONTENT_TYPE_NAME,
            About.CONTENT_TYPE_NAME
        }
    });
    features.UseWebPageRouting();   //URLs for page content types
});

builder.Services.AddAuthentication();
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.InitKentico();

app.UseStaticFiles();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseKentico();

app.Kentico().MapRoutes();
app.MapControllerRoute(
    name: "NewsDetail",
    pattern: "news/{guid}",
    defaults: new { controller = "NewsDetail", action = "Index" });

app.MapControllerRoute(
    name: "ContactForm",
    pattern: "contact/submit",
    defaults: new { controller = "ContactForm", action = "Submit" });

// Custom routes 

app.Run();
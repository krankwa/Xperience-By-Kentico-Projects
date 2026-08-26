using CMS.DataEngine;
using CMS.OnlineForms;

using Microsoft.AspNetCore.Mvc;

namespace HomePro;

public class NewsletterFormController : Controller
{
    private readonly IBizFormInfoProvider bizFormInfoProvider;

    public NewsletterFormController(IBizFormInfoProvider bizFormInfoProvider)
    {
        this.bizFormInfoProvider = bizFormInfoProvider;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return BadRequest("A valid email address is required.");
        }

        // code name here !
        var newsletterFormInfo = bizFormInfoProvider.Get("Email");
        if (newsletterFormInfo is null)
        {
            return NotFound("Form not found.");
        }

        try
        {
            var newsletterFormClass = DataClassInfoProvider.GetDataClassInfo(newsletterFormInfo.FormClassID);

            var formSubmission = BizFormItem.New(newsletterFormClass.ClassName);

            formSubmission.SetValue("Email", email);

            formSubmission.Insert();
        }
        catch
        {
            return StatusCode(500, "The subscription could not be saved.");
        }

        TempData["NewsletterSuccess"] = "Thank you for subscribing!";

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(string.IsNullOrEmpty(referer) ? "/" : referer);
    }
}
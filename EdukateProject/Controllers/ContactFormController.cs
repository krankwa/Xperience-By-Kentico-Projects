using CMS.DataEngine;
using CMS.OnlineForms;

using Microsoft.AspNetCore.Mvc;

namespace Edukate;

public class ContactFormController : Controller
{
    private readonly IBizFormInfoProvider bizFormInfoProvider;

    public ContactFormController(IBizFormInfoProvider bizFormInfoProvider)
    {
        this.bizFormInfoProvider = bizFormInfoProvider;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(string name, string email, string subject, string message)
    {
        //server-side validation — the client script is UX, this is the safety net
        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(subject)
            || string.IsNullOrWhiteSpace(message))
        {
            return BadRequest("All fields are required.");
        }

        //look the form up by its CODE NAME — must equal the Form Builder code name exactly
        var contactFormInfo = bizFormInfoProvider.Get("ContactForm");
        if (contactFormInfo is null)
        {
            return NotFound("Form not found.");
        }

        try
        {
            //resolve the form's data class (the auto-created table)
            var contactFormClass = DataClassInfoProvider.GetDataClassInfo(contactFormInfo.FormClassID);

            var formSubmission = BizFormItem.New(contactFormClass.ClassName);

            //column names = the field Names set in Form Builder (T6.1)
            formSubmission.SetValue("Name", name);
            formSubmission.SetValue("Email", email);
            formSubmission.SetValue("Subject", subject);
            formSubmission.SetValue("Message", message);

            //save → appears under the form's Submissions
            formSubmission.Insert();
        }
        catch
        {
            return StatusCode(500, "The message could not be saved.");
        }

        TempData["ContactSuccess"] = "Thank you for your message. We will get back to you soon.";

        //the widget sits on Home AND Contact — return to whichever page posted
        var referer = Request.Headers["Referer"].ToString();
        return Redirect(string.IsNullOrEmpty(referer) ? "/" : referer);
    }
}
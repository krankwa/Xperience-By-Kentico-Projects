using CMS.DataEngine;
using CMS.OnlineForms;

using Microsoft.AspNetCore.Mvc;

namespace Edukate;

public class SignUpFormController : Controller
{
    private readonly IBizFormInfoProvider bizFormInfoProvider;

    public SignUpFormController(IBizFormInfoProvider bizFormInfoProvider)
    {
        this.bizFormInfoProvider = bizFormInfoProvider;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(string name, string email, string course)
    {
        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(course))
        {
            return BadRequest("All fields are required.");
        }

        //code name contract — must equal the Form Builder code name exactly (T6.2)
        var signUpFormInfo = bizFormInfoProvider.Get("SignUpForm");
        if (signUpFormInfo is null)
        {
            return NotFound("Form not found.");
        }

        try
        {
            var signUpFormClass = DataClassInfoProvider.GetDataClassInfo(signUpFormInfo.FormClassID);

            var formSubmission = BizFormItem.New(signUpFormClass.ClassName);

            formSubmission.SetValue("Name", name);
            formSubmission.SetValue("Email", email);
            formSubmission.SetValue("Course", course);

            formSubmission.Insert();
        }
        catch
        {
            return StatusCode(500, "The signup could not be saved.");
        }

        TempData["SignupSuccess"] = "Thank you for signing up! We will contact you shortly.";

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(string.IsNullOrEmpty(referer) ? "/" : referer);
    }
}
using CMS.DataEngine;
using CMS.OnlineForms;

using Microsoft.AspNetCore.Mvc;

namespace UniNews;

public class ContactFormController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(
        string firstName, string lastName, string email, string subject, string message)
    {
        //look the form up by its CODE NAME 
        var contactFormInfo = BizFormInfo.Provider.Get("GetInTouch");
        if (contactFormInfo is null)
        {
            return NotFound("Form not found.");
        }

        //resolve the form's data class (the auto-created table)
        var contactFormClass = DataClassInfoProvider.GetDataClassInfo(contactFormInfo.FormClassID);

        //new form item for that class
        var formSubmission = BizFormItem.New(contactFormClass.ClassName);

        //column names = the field Names you set in Form Builder
        formSubmission.SetValue("FirstName", firstName);
        formSubmission.SetValue("LastName", lastName);
        formSubmission.SetValue("Email", email);
        formSubmission.SetValue("Subject", subject);
        formSubmission.SetValue("Message", message);

        //save → appears under the form's Submissions
        formSubmission.Insert();

        TempData["ContactSuccess"] = "Thank you for submitting the form.";
        return Redirect("/about");
    }
}
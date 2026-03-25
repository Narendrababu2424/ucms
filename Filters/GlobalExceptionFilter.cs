using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ucms.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            Debug.WriteLine("===== Exception Caught =====");
            Debug.WriteLine($"Message: {context.Exception.Message}");
            Debug.WriteLine($"Stack Trace: {context.Exception.StackTrace}");

            context.Result = new RedirectToActionResult("Error", "Home", null);
            context.ExceptionHandled = true;
        }
    }
}
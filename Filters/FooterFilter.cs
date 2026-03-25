using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ucms.Filters
{
    public class FooterFilter : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ViewResult viewResult)
            {
                viewResult.ViewData["FooterMessage"] = "Conestoga College - UCMS © 2026 – Confidential Academic System";
            }

            Debug.WriteLine("===== Result Executing =====");
            Debug.WriteLine("Footer message added before view rendering.");
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            Debug.WriteLine("===== Result Executed =====");
            Debug.WriteLine($"View finished rendering at: {DateTime.Now}");
        }
    }
}
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ucms.Filters
{
    public class ActivityLogFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var username = context.HttpContext.User.Identity != null &&
                           context.HttpContext.User.Identity.IsAuthenticated
                           ? context.HttpContext.User.Identity.Name
                           : "Guest";

            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];
            var timestamp = DateTime.Now;

            context.HttpContext.Items["StartTime"] = timestamp;

            Debug.WriteLine("===== Action Executing =====");
            Debug.WriteLine($"User: {username}");
            Debug.WriteLine($"Controller: {controllerName}");
            Debug.WriteLine($"Action: {actionName}");
            Debug.WriteLine($"Start Time: {timestamp}");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.HttpContext.Items["StartTime"] != null)
            {
                var startTime = (DateTime)context.HttpContext.Items["StartTime"];
                var endTime = DateTime.Now;
                var duration = endTime - startTime;
                var success = context.Exception == null ? "Success" : "Failed";

                Debug.WriteLine("===== Action Executed =====");
                Debug.WriteLine($"End Time: {endTime}");
                Debug.WriteLine($"Duration: {duration.TotalMilliseconds} ms");
                Debug.WriteLine($"Status: {success}");
            }
        }
    }
}
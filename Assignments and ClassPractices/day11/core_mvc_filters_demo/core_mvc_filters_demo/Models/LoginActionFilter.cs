using Microsoft.AspNetCore.Mvc.Filters; 
using System.Diagnostics;

namespace core_mvc_filters_demo.Models
{
    public class LoginActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Log the action execution start
            Debug.WriteLine($"[Log] Executing {context.ActionDescriptor.DisplayName} ");
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Log the action execution end
            Debug.WriteLine($"[Log] Executing {context.ActionDescriptor.DisplayName} ");
        }
    }
}

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StoreFlow.Library.Shared.Exceptions;
using System.Net;

namespace StoreFlow.Client.Filters
{
    /* Create API Exception Filters here
     *  - can probably merge this into some master Exception class
     *  - for now it is so we can filter:
     *      - all the API Validation exceptions
     *      - Auth failure (Authentication + Authorization) - non API-Validation exception
     */
    public class ApiExceptionFilter : IAsyncExceptionFilter
    {
        public async Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception is HttpRequestException httpEx)
            {
                if (httpEx.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
                    context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                    context.ExceptionHandled = true;
                    return;
                }
                if (httpEx.StatusCode == HttpStatusCode.Forbidden)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    context.ExceptionHandled = true;
                    return;
                }

                context.Result = new ViewResult { ViewName = "ApiOffline" };
                context.ExceptionHandled = true;
                return;
            }

            if (context.Exception is ApiValidationException apiEx)
            {
                if (apiEx.StatusCode == 401)
                {
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
                    context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                    context.ExceptionHandled = true;
                }
                else if (apiEx.StatusCode == 403)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    context.ExceptionHandled = true;
                }
            }
        }
    }
}

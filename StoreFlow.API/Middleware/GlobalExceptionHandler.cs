using StoreFlow.API.Exceptions;
using System.Net;
using System.Text.Json;

namespace StoreFlow.API.Middleware
{
    /* Meant to catch API exceptions globally
     * rather than writing each catch out, we can handle them in one place
     * You attach this after adding your services as MiddleWare for your
     * Services in Program.cs: 
     *  - app.UseMiddleware<GlobalExceptionHandler>();
     */
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        public GlobalExceptionHandler(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = ex switch
                {
                    NotFoundException => (int)HttpStatusCode.NotFound,
                    BusinessRuleException => (int)HttpStatusCode.BadRequest,
                    _ => (int)HttpStatusCode.InternalServerError
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = ex.Message }));
            }
        }
    }
}

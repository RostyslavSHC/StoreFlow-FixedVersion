using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using StoreFlow.Client.Filters;
using StoreFlow.Client.Infrastructure;
using StoreFlow.Client.Services;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// attach controllers with ApiExceptionFilter extension as a catch all for service errors
// can use this to hard redirect to specific views on whatever errors you set up
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

// api base, default to local
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5000/";

// Add authentication - manage sessions through cookies
// if stale, redirect for re-authentication from IdentityApi
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // time out any stale session then redirect
        options.Cookie.Name = ".StoreFlow.Client.Auth";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        // changing to 5 for testing
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = false;
    });

// Add Authorization
builder.Services.AddAuthorization();
builder.Services.AddHttpClient("IdentityApi", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BearerTokenHandler>();
// Add All API Clients - extension method for Services
builder.Services.AddAllApiClients(client => client.BaseAddress = new Uri(apiBaseUrl));
builder.Services.Configure<Microsoft.AspNetCore.Builder.RequestLocalizationOptions>(options =>
    options.SetDefaultCulture("en-CA").AddSupportedCultures("en-CA").AddSupportedUICultures("en-CA"));
builder.Services.AddHttpClient<ISaleApiService, SaleApiService>(client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHttpClient<IStaffApiService, StaffApiService>(client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BearerTokenHandler>();


// build
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}


app.UseStaticFiles();
app.UseRequestLocalization();
app.UseRouting();
// authenticate first
app.UseAuthentication();
// check expired
app.Use(async (ctx, next) =>
{
    // if expired JWT then try redirect to login again
    try { await next(); }
    catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized && ctx.User?.Identity?.IsAuthenticated == true)
    {
        await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var returnUrl = Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString);
        ctx.Response.Redirect($"/Account/Login?returnUrl={returnUrl}");
    }
});
// authorization next
app.UseAuthorization();
// Default controller route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// Run
app.Run();

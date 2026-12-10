using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StoreFlow.API.Data;
using StoreFlow.API.Middleware;
using StoreFlow.API.Services;
using StoreFlow.Library.Shared.Interfaces;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// typical config
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application Database Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// add the context accessor for specific operations
builder.Services.AddHttpContextAccessor();

// Add IdentityUser management
builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// set JWT key from configuration
var jwtKey = builder.Configuration["JwtSettings:Key"];
// set JWT key fallback in case secret key setting fails or we are in debug/testing
if (string.IsNullOrWhiteSpace(jwtKey))
{
    jwtKey = "DesignTimeFallbackKey_SetRealKeyInUserSecrets_32Chars!";
}

// Authentication
// JWT configuration
// Validate Issuer, Audience, and Lifetime
// Issuer = API
// Audience = Client
// Sign in - from set secret key
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            // Check the issuer or default to API as the issuer.
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "StoreFlow.API",
            // Check the audience/receiver or default to Client as the audience.
            ValidAudience = builder.Configuration["JwtSettings:Audience"] ?? "StoreFlow.Client",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Add Authorization
builder.Services.AddAuthorization();


// Add Scoped Sevice (Service Interface, and actual Service)
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IDealService, DealService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IShoppingCartService, ShoppingCartService>();
builder.Services.AddScoped<IShoppingCartItemService, ShoppingCartItemService>();
builder.Services.AddScoped<ISubCategoryService, SubCategoryService>();
builder.Services.AddScoped<PosCustomerContextHelper>();
builder.Services.AddScoped<IShoppingCartItemService, PosShoppingCartItemService>();
builder.Services.AddScoped<IOrderService, PosOrderService>();
builder.Services.AddScoped<ICustomerService, PosCustomerService>();
var app = builder.Build();


// Global Excpetion Handler - so we can route all exceptions through one spot rather than rewrite each single exception handle
app.UseMiddleware<GlobalExceptionHandler>();

// Swagger enable
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ALWAYS USE Authentication before Authorization
app.UseAuthentication();
app.UseAuthorization();

// map controllers
app.MapControllers();

// Seed DB within Scope
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(db, scope.ServiceProvider);
}

// Run APP
app.Run();













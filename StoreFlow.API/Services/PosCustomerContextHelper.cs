using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using System.Security.Claims;

namespace StoreFlow.API.Services
{
    public class PosCustomerContextHelper
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _http;

        public PosCustomerContextHelper(AppDbContext context, IHttpContextAccessor http)
        {
            _context = context;
            _http = http;
        }

        public bool IsAdmin => _http.HttpContext?.User?.IsInRole("Admin") == true;

        public async Task<CustomerEntity?> ResolveExistingCustomerAsync()
        {
            var user = _http.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("sub");
            var email = user?.FindFirstValue(ClaimTypes.Email)
                      ?? user?.FindFirstValue("email")
                      ?? user?.Identity?.Name;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                var byId = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);
                if (byId != null) return byId;
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                return await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            }

            return null;
        }

        public async Task<CustomerEntity> GetOrCreateCurrentCustomerAsync(
            string fallbackEmail = "guest@pos.local",
            string fallbackLastName = "Member")
        {
            var existing = await ResolveExistingCustomerAsync();
            if (existing != null) return existing;

            var user = _http.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("sub");
            var email = user?.FindFirstValue(ClaimTypes.Email)
                        ?? user?.FindFirstValue("email")
                        ?? user?.Identity?.Name
                        ?? fallbackEmail;
            var namePart = email.Split('@')[0];

            var cust = new CustomerEntity
            {
                UserId = userId,
                FirstName = namePart,
                LastName = fallbackLastName,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
            _context.Customers.Add(cust);
            await _context.SaveChangesAsync();
            return cust;
        }

        public async Task<ShoppingCartEntity> GetOrCreateCurrentCartAsync()
        {
            var cust = await GetOrCreateCurrentCustomerAsync();
            var cart = await _context.ShoppingCarts.FirstOrDefaultAsync(c => c.CustomerId == cust.CustomerId);
            if (cart == null)
            {
                cart = new ShoppingCartEntity
                {
                    CustomerId = cust.CustomerId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();
            }
            return cart;
        }
    }
}


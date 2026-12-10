using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class PosShoppingCartItemService : IShoppingCartItemService
    {
        private readonly AppDbContext _context;
        private readonly PosCustomerContextHelper _customerContext;

        public PosShoppingCartItemService(AppDbContext context, PosCustomerContextHelper customerContext)
        {
            _context = context;
            _customerContext = customerContext;
        }

        private async Task<DealEntity?> GetBestActiveDealAsync(ProductEntity product)
        {
            return await _context.Deals
                .Where(d => d.IsActive && d.DiscountPercent > 0 && (
                    d.ProductId == product.ProductId ||
                    (d.ProductId == null && d.CategoryId == product.CategoryId) ||
                    (d.ProductId == null && d.CategoryId == null)
                ))
                .OrderByDescending(d => d.DiscountPercent)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ShoppingCartItemDto>> GetAllAsync()
        {
            var cart = await _customerContext.GetOrCreateCurrentCartAsync();
            var items = await _context.ShoppingCartItems
                .Include(x => x.ShoppingCart)
                .Include(x => x.Product)
                .Where(x => x.ShoppingCartId == cart.ShoppingCartId)
                .AsNoTracking()
                .ToListAsync();

            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.ShoppingCartName = x.ShoppingCart == null ? string.Empty : "#" + x.ShoppingCart.ShoppingCartId;
                dto.ProductName = x.Product?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<ShoppingCartItemDto?> GetByIdAsync(int shoppingCartItemId)
        {
            var entity = await _context.ShoppingCartItems
                .Include(x => x.ShoppingCart)
                .Include(x => x.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShoppingCartItemId == shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);
            var dto = entity.ToDto();
            dto.ShoppingCartName = entity.ShoppingCart == null ? string.Empty : "#" + entity.ShoppingCart.ShoppingCartId;
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            return dto;
        }

        public async Task<ShoppingCartItemDto> CreateAsync(CreateShoppingCartItemDto dto)
        {
            var cart = dto.ShoppingCartId > 0
                ? await _context.ShoppingCarts.FindAsync(dto.ShoppingCartId) ?? await _customerContext.GetOrCreateCurrentCartAsync()
                : await _customerContext.GetOrCreateCurrentCartAsync();

            var product = await _context.Products.FindAsync(dto.ProductId)
                ?? throw new NotFoundException(nameof(ProductEntity), dto.ProductId);

            var bestDeal = await GetBestActiveDealAsync(product);
            var qty = Math.Max(1, dto.Quantity);
            var existing = await _context.ShoppingCartItems
                .FirstOrDefaultAsync(x => x.ShoppingCartId == cart.ShoppingCartId && x.ProductId == product.ProductId);

            if (existing != null)
            {
                existing.Quantity += qty;
                existing.UnitPrice = product.Price;
                if (bestDeal != null && (string.IsNullOrWhiteSpace(existing.CouponCode) || existing.CouponCode.StartsWith("DEAL:")))
                {
                    existing.DiscountAmount = Math.Round(product.Price * existing.Quantity * (bestDeal.DiscountPercent / 100m), 2);
                    existing.CouponCode = $"DEAL:{bestDeal.DiscountPercent:0}% OFF";
                }
                await _context.SaveChangesAsync();
                var updDto = existing.ToDto();
                updDto.ProductName = product.Name;
                return updDto;
            }

            decimal dealDiscount = bestDeal != null
                ? Math.Round(product.Price * qty * (bestDeal.DiscountPercent / 100m), 2)
                : 0m;

            var entity = new ShoppingCartItemEntity
            {
                ShoppingCartId = cart.ShoppingCartId,
                ProductId = product.ProductId,
                Quantity = qty,
                UnitPrice = product.Price,
                DiscountAmount = dealDiscount,
                CouponCode = bestDeal != null ? $"DEAL:{bestDeal.DiscountPercent:0}% OFF" : null
            };
            _context.ShoppingCartItems.Add(entity);
            await _context.SaveChangesAsync();

            var res = entity.ToDto();
            res.ProductName = product.Name;
            return res;
        }

        public async Task<ShoppingCartItemDto> UpdateAsync(int shoppingCartItemId, UpdateShoppingCartItemDto dto)
        {
            var entity = await _context.ShoppingCartItems
                .Include(x => x.Product)
                .FirstOrDefaultAsync(x => x.ShoppingCartItemId == shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);

            entity.Quantity = Math.Max(1, dto.Quantity);
            if (entity.Product != null)
            {
                entity.UnitPrice = entity.Product.Price;
                if (!string.IsNullOrWhiteSpace(entity.CouponCode) && entity.CouponCode.StartsWith("DEAL:"))
                {
                    var bestDeal = await GetBestActiveDealAsync(entity.Product);
                    entity.DiscountAmount = bestDeal != null
                        ? Math.Round(entity.UnitPrice * entity.Quantity * (bestDeal.DiscountPercent / 100m), 2)
                        : 0m;
                }
            }
            else if (dto.UnitPrice > 0)
            {
                entity.UnitPrice = dto.UnitPrice;
            }

            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int shoppingCartItemId)
        {
            var entity = await _context.ShoppingCartItems.FindAsync(shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);
            _context.ShoppingCartItems.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}



using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class CouponService : ICouponService
    {
        private readonly AppDbContext _context;

        public CouponService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CouponDto>> GetAllAsync()
        {
            var items = await _context.Coupons
                .Include(x => x.Product)
                .Include(x => x.Category)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.ProductName = x.Product?.Name ?? string.Empty;
                dto.CategoryName = x.Category?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<CouponDto?> GetByIdAsync(int couponId)
        {
            var entity = await _context.Coupons
                .Include(x => x.Product)
                .Include(x => x.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CouponId == couponId);
            if (entity == null) throw new NotFoundException(nameof(CouponEntity), couponId);
            var dto = entity.ToDto();
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            dto.CategoryName = entity.Category?.Name ?? string.Empty;
            return dto;
        }

        public async Task<CouponDto> CreateAsync(CreateCouponDto dto)
        {
            var entity = dto.ToEntity();
            _context.Coupons.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<CouponDto> UpdateAsync(int couponId, UpdateCouponDto dto)
        {
            var entity = await _context.Coupons.FindAsync(couponId);
            if (entity == null) throw new NotFoundException(nameof(CouponEntity), couponId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int couponId)
        {
            var entity = await _context.Coupons.FindAsync(couponId);
            if (entity == null) throw new NotFoundException(nameof(CouponEntity), couponId);
            _context.Coupons.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}


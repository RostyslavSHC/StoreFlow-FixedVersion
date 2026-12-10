using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class SubCategoryMapper
    {
        public static SubCategoryDto ToDto(this SubCategoryEntity entity)
        {
            return new SubCategoryDto
            {
                Name = entity.Name,
                Description = entity.Description,
                IsActive = entity.IsActive,
                CategoryId = entity.CategoryId,
                SubCategoryId = entity.SubCategoryId,
                CategoryName = entity.Category != null ? entity.Category.Name : string.Empty,
            };
        }

        public static SubCategoryEntity ToEntity(this CreateSubCategoryDto dto)
        {
            return new SubCategoryEntity
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
            };
        }

        public static void ApplyTo(this UpdateSubCategoryDto dto, SubCategoryEntity entity)
        {
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.CategoryId = dto.CategoryId;
            entity.SubCategoryId = dto.SubCategoryId;
        }
    }
}

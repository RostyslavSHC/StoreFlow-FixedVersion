using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class CategoryMapper
    {
        public static CategoryDto ToDto(this CategoryEntity entity)
        {
            return new CategoryDto
            {
                Name = entity.Name,
                Description = entity.Description,
                IsActive = entity.IsActive,
                CategoryId = entity.CategoryId,
            };
        }

        public static CategoryEntity ToEntity(this CreateCategoryDto dto)
        {
            return new CategoryEntity
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive,
            };
        }

        public static void ApplyTo(this UpdateCategoryDto dto, CategoryEntity entity)
        {
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.CategoryId = dto.CategoryId;
        }
    }
}

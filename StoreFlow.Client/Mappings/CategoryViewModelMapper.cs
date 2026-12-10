using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class CategoryViewModelMapper
    {
        public static CategoryFormViewModel ToFormViewModel(this CategoryDto dto)
        {
            return new CategoryFormViewModel
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
            };
        }

        public static CreateCategoryDto ToCreateDto(this CategoryFormViewModel vm)
        {
            return new CreateCategoryDto
            {
                Name = vm.Name,
                Description = vm.Description,
                IsActive = vm.IsActive,
            };
        }

        public static UpdateCategoryDto ToUpdateDto(this CategoryFormViewModel vm)
        {
            return new UpdateCategoryDto
            {
                Name = vm.Name,
                Description = vm.Description,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
            };
        }
    }
}

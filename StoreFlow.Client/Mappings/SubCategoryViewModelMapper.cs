using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class SubCategoryViewModelMapper
    {
        public static SubCategoryFormViewModel ToFormViewModel(this SubCategoryDto dto)
        {
            return new SubCategoryFormViewModel
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,
            };
        }

        public static CreateSubCategoryDto ToCreateDto(this SubCategoryFormViewModel vm)
        {
            return new CreateSubCategoryDto
            {
                Name = vm.Name,
                Description = vm.Description,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
            };
        }

        public static UpdateSubCategoryDto ToUpdateDto(this SubCategoryFormViewModel vm)
        {
            return new UpdateSubCategoryDto
            {
                Name = vm.Name,
                Description = vm.Description,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
                SubCategoryId = vm.SubCategoryId,
            };
        }
    }
}

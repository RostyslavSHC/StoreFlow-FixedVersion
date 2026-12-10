using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class CustomerViewModelMapper
    {
        public static CustomerFormViewModel ToFormViewModel(this CustomerDto dto)
        {
            return new CustomerFormViewModel
            {
                UserId = dto.UserId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                LoyaltyPoints = dto.LoyaltyPoints,
                CreatedAt = dto.CreatedAt,
                CustomerId = dto.CustomerId,
            };
        }

        public static CreateCustomerDto ToCreateDto(this CustomerFormViewModel vm)
        {
            return new CreateCustomerDto
            {
                UserId = vm.UserId,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Phone = vm.Phone,
                Address = vm.Address,
                LoyaltyPoints = vm.LoyaltyPoints,
                CreatedAt = vm.CreatedAt,
            };
        }

        public static UpdateCustomerDto ToUpdateDto(this CustomerFormViewModel vm)
        {
            return new UpdateCustomerDto
            {
                UserId = vm.UserId,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Phone = vm.Phone,
                Address = vm.Address,
                LoyaltyPoints = vm.LoyaltyPoints,
                CreatedAt = vm.CreatedAt,
                CustomerId = vm.CustomerId,
            };
        }
    }
}

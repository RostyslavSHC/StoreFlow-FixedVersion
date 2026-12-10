using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class CustomerMapper
    {
        public static CustomerDto ToDto(this CustomerEntity entity)
        {
            return new CustomerDto
            {
                UserId = entity.UserId,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email,
                Phone = entity.Phone,
                Address = entity.Address,
                LoyaltyPoints = entity.LoyaltyPoints,
                CreatedAt = entity.CreatedAt,
                CustomerId = entity.CustomerId,
                TotalOrders = entity.TotalOrders,
                TotalSpent = entity.TotalSpent,
                CurrentCartValue = entity.CurrentCartValue,
                LastPurchaseDate = entity.LastPurchaseDate,
            };
        }

        public static CustomerEntity ToEntity(this CreateCustomerDto dto)
        {
            return new CustomerEntity
            {
                UserId = dto.UserId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                LoyaltyPoints = dto.LoyaltyPoints,
                CreatedAt = dto.CreatedAt,
            };
        }

        public static void ApplyTo(this UpdateCustomerDto dto, CustomerEntity entity)
        {
            entity.UserId = dto.UserId;
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.Address = dto.Address;
            entity.LoyaltyPoints = dto.LoyaltyPoints;
            entity.CreatedAt = dto.CreatedAt;
            entity.CustomerId = dto.CustomerId;
        }
    }
}

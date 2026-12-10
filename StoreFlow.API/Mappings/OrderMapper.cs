using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class OrderMapper
    {
        public static OrderDto ToDto(this OrderEntity entity)
        {
            return new OrderDto
            {
                OrderNumber = entity.OrderNumber,
                CustomerId = entity.CustomerId,
                OrderDate = entity.OrderDate,
                SubTotal = entity.SubTotal,
                TaxAmount = entity.TaxAmount,
                TotalAmount = entity.TotalAmount,
                Status = entity.Status,
                ReturnReason = entity.ReturnReason,
                IsDefectiveReturn = entity.IsDefectiveReturn,
                OrderId = entity.OrderId,
                CustomerName = entity.Customer != null ? (entity.Customer.FirstName + " " + entity.Customer.LastName).Trim() : string.Empty,
            };
        }

        public static OrderEntity ToEntity(this CreateOrderDto dto)
        {
            return new OrderEntity
            {
                OrderNumber = dto.OrderNumber,
                CustomerId = dto.CustomerId,
                OrderDate = dto.OrderDate,
                SubTotal = dto.SubTotal,
                TaxAmount = dto.TaxAmount,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status,
                ReturnReason = dto.ReturnReason,
                IsDefectiveReturn = dto.IsDefectiveReturn,
            };
        }

        public static void ApplyTo(this UpdateOrderDto dto, OrderEntity entity)
        {
            entity.OrderNumber = dto.OrderNumber;
            entity.CustomerId = dto.CustomerId;
            entity.OrderDate = dto.OrderDate;
            entity.SubTotal = dto.SubTotal;
            entity.TaxAmount = dto.TaxAmount;
            entity.TotalAmount = dto.TotalAmount;
            entity.Status = dto.Status;
            entity.ReturnReason = dto.ReturnReason;
            entity.IsDefectiveReturn = dto.IsDefectiveReturn;
            entity.OrderId = dto.OrderId;
        }
    }
}

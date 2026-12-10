using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class OrderViewModelMapper
    {
        public static OrderFormViewModel ToFormViewModel(this OrderDto dto)
        {
            return new OrderFormViewModel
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
                OrderId = dto.OrderId,
            };
        }

        public static CreateOrderDto ToCreateDto(this OrderFormViewModel vm)
        {
            return new CreateOrderDto
            {
                OrderNumber = vm.OrderNumber,
                CustomerId = vm.CustomerId,
                OrderDate = vm.OrderDate,
                SubTotal = vm.SubTotal,
                TaxAmount = vm.TaxAmount,
                TotalAmount = vm.TotalAmount,
                Status = vm.Status,
                ReturnReason = vm.ReturnReason,
                IsDefectiveReturn = vm.IsDefectiveReturn,
            };
        }

        public static UpdateOrderDto ToUpdateDto(this OrderFormViewModel vm)
        {
            return new UpdateOrderDto
            {
                OrderNumber = vm.OrderNumber,
                CustomerId = vm.CustomerId,
                OrderDate = vm.OrderDate,
                SubTotal = vm.SubTotal,
                TaxAmount = vm.TaxAmount,
                TotalAmount = vm.TotalAmount,
                Status = vm.Status,
                ReturnReason = vm.ReturnReason,
                IsDefectiveReturn = vm.IsDefectiveReturn,
                OrderId = vm.OrderId,
            };
        }
    }
}

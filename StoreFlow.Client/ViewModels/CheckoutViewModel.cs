using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.ViewModels;

public class CheckoutViewModel : CheckoutRequestDto
{
    public bool IsStaffCheckout { get; set; }
    public List<CheckoutProductDto> Products { get; set; } = new();
}

public class RefundViewModel : RefundRequestDto
{
    public SaleDto Sale { get; set; } = new();
}

public class StaffViewModel
{
    public CreateStaffDto NewStaff { get; set; } = new();
    public List<StaffDto> Staff { get; set; } = new();
}

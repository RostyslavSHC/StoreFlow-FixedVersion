using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using StoreFlow.Client.Controllers;
using StoreFlow.Client.Services;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Exceptions;

namespace StoreFlow.Tests;

[TestClass]
public class SalesControllerTests
{
    [TestMethod]
    public async Task StaffCheckout_InvalidModel_DoesNotCallCheckoutApi()
    {
        var service = new Mock<ISaleApiService>();
        service.Setup(s => s.GetProductsAsync()).ReturnsAsync(new List<CheckoutProductDto>());
        var controller = new SalesController(service.Object);
        controller.ModelState.AddModelError("Items", "Select an item");
        var result = await controller.StaffCheckout(new CheckoutViewModel()) as ViewResult;
        Assert.AreEqual("Checkout", result!.ViewName);
        service.Verify(s => s.CheckoutAsync(It.IsAny<CheckoutRequestDto>(), It.IsAny<bool>()), Times.Never);
    }

    [TestMethod]
    public async Task StaffCheckout_ApiRejectsPayment_ShowsErrorAndRetainsCart()
    {
        var service = new Mock<ISaleApiService>();
        service.Setup(s => s.GetProductsAsync()).ReturnsAsync(new List<CheckoutProductDto>());
        service.Setup(s => s.CheckoutAsync(It.IsAny<CheckoutRequestDto>(), true)).ThrowsAsync(new ApiValidationException("Insufficient cash"));
        var controller = new SalesController(service.Object);
        var model = new CheckoutViewModel { Items = new() { new() { ProductId = 1, Quantity = 2 } } };
        var result = await controller.StaffCheckout(model) as ViewResult;
        Assert.AreSame(model, result!.Model); Assert.IsFalse(controller.ModelState.IsValid);
        Assert.AreEqual(2, model.Items[0].Quantity);
    }

    [TestMethod]
    public async Task SelfCheckout_Success_RedirectsToReceipt()
    {
        var service = new Mock<ISaleApiService>();
        var token = Guid.NewGuid();
        service.Setup(s => s.CheckoutAsync(It.IsAny<CheckoutRequestDto>(), false)).ReturnsAsync(new SaleDto { SaleId = 7, ReceiptToken = token });
        var result = await new SalesController(service.Object).SelfCheckout(new CheckoutViewModel()) as RedirectToActionResult;
        Assert.AreEqual("Receipt", result!.ActionName); Assert.AreEqual(7, result.RouteValues!["id"]); Assert.AreEqual(token, result.RouteValues["token"]);
    }
}

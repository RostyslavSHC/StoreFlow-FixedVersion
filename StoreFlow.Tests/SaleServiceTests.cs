using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Services;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Tests;

[TestClass]
public class SaleServiceTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _db = null!;
    private SaleService _service = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        await _db.Database.EnsureCreatedAsync();
        var category = new CategoryEntity { Name = "Test category" };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        _db.Products.AddRange(
            new ProductEntity { ProductId = 1, Name = "Taxed item", Sku = "SKU-1", Barcode = "12345", Price = 10m, TaxRate = 13m, CategoryId = category.CategoryId },
            new ProductEntity { ProductId = 2, Name = "Exempt item", Sku = "SKU-2", Price = 5m, TaxRate = 0m, CategoryId = category.CategoryId });
        _db.Inventory.AddRange(new InventoryEntity { ProductId = 1, OnHand = 10 }, new InventoryEntity { ProductId = 2, OnHand = 10 });
        await _db.SaveChangesAsync();
        _service = new SaleService(_db);
    }

    [TestCleanup]
    public async Task Cleanup() { await _db.DisposeAsync(); await _connection.DisposeAsync(); }

    private static CheckoutRequestDto Request(int quantity = 1) => new()
    {
        PaymentMethod = PaymentMethod.DebitCard, TestCardCode = "TEST1234",
        Items = new() { new() { ProductId = 1, Quantity = quantity } }
    };
    private async Task<SaleDto> Buy(CheckoutRequestDto request) => await _service.CheckoutAsync(request, CheckoutType.Staff, "cashier-1", "Alex");
    private static RefundRequestDto Return(int line, int quantity, bool restock = true) => new()
    { Reason = "Customer return", Items = new() { new() { SaleItemId = line, Quantity = quantity, Restock = restock } } };

    [TestMethod]
    public async Task Quote_MixedTaxesAndFixedDiscount_CalculatesAfterDiscount()
    {
        _db.Coupons.Add(new CouponEntity { Code = "SAVE3", DiscountType = "Fixed", DiscountValue = 3m, ExpiresAt = DateTime.UtcNow.AddDays(1) });
        await _db.SaveChangesAsync();
        var request = Request(); request.PromotionCode = "save3"; request.Items.Add(new() { ProductId = 2, Quantity = 1 });
        var sale = await _service.QuoteAsync(request);
        Assert.AreEqual(15m, sale.Subtotal);
        Assert.AreEqual(3m, sale.DiscountTotal);
        Assert.AreEqual(1.04m, sale.TaxTotal);
        Assert.AreEqual(13.04m, sale.Total);
        Assert.AreEqual(0, await _db.Sales.CountAsync());
    }

    [TestMethod]
    public async Task Checkout_Cash_RecordsCashierChangeAndSnapshots()
    {
        var request = Request(2); request.PaymentMethod = PaymentMethod.Cash; request.CashReceived = 25m;
        var sale = await Buy(request);
        Assert.AreEqual(22.60m, sale.Total); Assert.AreEqual(2.40m, sale.ChangeDue); Assert.AreEqual("Alex", sale.CashierName);
        Assert.AreEqual(8, (await _db.Inventory.SingleAsync(i => i.ProductId == 1)).OnHand);
        var product = await _db.Products.FindAsync(1); product!.Name = "Renamed"; product.Price = 99m; product.TaxRate = 0;
        await _db.SaveChangesAsync();
        var receipt = await _service.GetByIdAsync(sale.SaleId, null, true);
        Assert.AreEqual("Taxed item", receipt!.Items[0].ProductName); Assert.AreEqual(13m, receipt.Items[0].TaxRate);
        Assert.AreEqual(22.60m, receipt.Total);
    }

    [TestMethod]
    public async Task Checkout_Retry_DoesNotCreateAnotherSaleOrDeductAgain()
    {
        var request = Request(); var first = await Buy(request); var retry = await Buy(request);
        Assert.AreEqual(first.SaleId, retry.SaleId); Assert.AreEqual(1, await _db.Sales.CountAsync());
        Assert.AreEqual(9, (await _db.Inventory.SingleAsync(i => i.ProductId == 1)).OnHand);
    }

    [TestMethod]
    public async Task Checkout_DeclinedCard_DoesNotChangeSalesOrStock()
    {
        var request = Request(); request.TestCardCode = "DECLINED";
        await Assert.ThrowsAsync<BusinessRuleException>(() => Buy(request));
        Assert.AreEqual(0, await _db.Sales.CountAsync()); Assert.AreEqual(10, (await _db.Inventory.FirstAsync()).OnHand);
    }

    [TestMethod]
    public async Task Checkout_SelfServiceCash_IsRejected()
    {
        var request = Request(); request.PaymentMethod = PaymentMethod.Cash; request.CashReceived = 20;
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CheckoutAsync(request, CheckoutType.SelfCheckout, null, null));
        Assert.AreEqual(0, await _db.Sales.CountAsync());
    }

    [TestMethod]
    public async Task Checkout_InsufficientCash_IsRejected()
    {
        var request = Request(); request.PaymentMethod = PaymentMethod.Cash; request.CashReceived = 10;
        await Assert.ThrowsAsync<BusinessRuleException>(() => Buy(request));
    }

    [TestMethod]
    public async Task Quote_DuplicateProducts_IsRejected()
    {
        var request = Request(); request.Items.Add(new() { ProductId = 1, Quantity = 1 });
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.QuoteAsync(request));
    }

    [TestMethod]
    public async Task Checkout_StockOnHold_CannotBeSold()
    {
        (await _db.Inventory.SingleAsync(i => i.ProductId == 1)).OnHold = 10; await _db.SaveChangesAsync();
        await Assert.ThrowsAsync<BusinessRuleException>(() => Buy(Request()));
    }

    [TestMethod]
    public async Task Receipt_AnonymousNeedsMatchingToken()
    {
        var sale = await Buy(Request());
        Assert.IsNull(await _service.GetByIdAsync(sale.SaleId, null, false));
        Assert.IsNull(await _service.GetByIdAsync(sale.SaleId, Guid.NewGuid(), false));
        Assert.IsNotNull(await _service.GetByIdAsync(sale.SaleId, sale.ReceiptToken, false));
    }

    [TestMethod]
    public async Task Refund_PartialApproval_RestocksOnlyReturnedQuantityAndRecordsTotal()
    {
        var sale = await Buy(Request(3));
        var refund = await _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 1), "cashier-1", "Alex");
        Assert.AreEqual(7, (await _db.Inventory.FirstAsync()).OnHand);
        Assert.AreEqual(11.30m, refund.Total);
        await _service.ReviewRefundAsync(refund.RefundId, true, "manager-1", "Manager");
        Assert.AreEqual(8, (await _db.Inventory.FirstAsync()).OnHand);
        var receipt = await _service.GetByIdAsync(sale.SaleId, null, true);
        Assert.AreEqual(11.30m, receipt!.RefundedTotal); Assert.AreEqual(2, receipt.Items[0].ReturnableQuantity);
        Assert.AreEqual("Manager", receipt.Refunds[0].ReviewedBy);
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.ReviewRefundAsync(refund.RefundId, true, "manager-1", "Manager"));
    }

    [TestMethod]
    public async Task Refund_PendingAndOverReturn_AreRejected()
    {
        var sale = await Buy(Request(2));
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 3), "staff", "Staff"));
        await _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 1), "staff", "Staff");
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 1), "staff", "Staff"));
    }

    [TestMethod]
    public async Task Refund_RejectThenDamagedApproval_LeavesStockUnchanged()
    {
        var sale = await Buy(Request());
        var first = await _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 1), "staff", "Staff");
        await _service.ReviewRefundAsync(first.RefundId, false, "manager", "Manager");
        var second = await _service.RequestRefundAsync(sale.SaleId, Return(sale.Items[0].SaleItemId, 1, false), "staff", "Staff");
        await _service.ReviewRefundAsync(second.RefundId, true, "manager", "Manager");
        Assert.AreEqual(9, (await _db.Inventory.FirstAsync()).OnHand);
        Assert.AreEqual(11.30m, (await _service.GetByIdAsync(sale.SaleId, null, true))!.RefundedTotal);
    }

    [TestMethod]
    public async Task Refund_ItemFromDifferentReceipt_IsRejected()
    {
        var first = await Buy(Request()); var second = await Buy(Request());
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.RequestRefundAsync(first.SaleId, Return(second.Items[0].SaleItemId, 1), "staff", "Staff"));
    }

    [TestMethod]
    public void Refund_RoundingAcrossThreeReturns_MatchesOriginalAmount()
    {
        decimal total = Enumerable.Range(0, 3).Sum(n => SaleCalculator.RefundPart(10m, 3, n, 1));
        Assert.AreEqual(10m, total);
    }
}

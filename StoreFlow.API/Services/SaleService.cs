using System.Data;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Services;

public class SaleService : ISaleService
{
    private readonly AppDbContext _context;
    public SaleService(AppDbContext context) => _context = context;

    public async Task<List<CheckoutProductDto>> GetProductsAsync()
    {
        return await _context.Products.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Name)
            .Select(p => new CheckoutProductDto
            {
                ProductId = p.ProductId, Name = p.Name, Sku = p.Sku, Barcode = p.Barcode,
                Price = p.Price, TaxRate = p.TaxRate,
                Available = _context.Inventory.Where(i => i.ProductId == p.ProductId)
                    .Select(i => i.OnHand - i.OnHold).FirstOrDefault()
            }).ToListAsync();
    }

    private async Task<SaleEntity> BuildSaleAsync(CheckoutRequestDto request)
    {
        if (request.Items == null || request.Items.Count == 0 || request.Items.Count > 100)
            throw new BusinessRuleException("Add between 1 and 100 different products.");
        if (request.Items.Any(i => i.Quantity < 1 || i.Quantity > 10000) ||
            request.Items.Select(i => i.ProductId).Distinct().Count() != request.Items.Count)
            throw new BusinessRuleException("Check quantities and combine duplicate products in the cart.");

        var ids = request.Items.Select(i => i.ProductId).ToList();
        var products = await _context.Products.Where(p => ids.Contains(p.ProductId)).ToListAsync();
        var inventory = await _context.Inventory.Where(i => ids.Contains(i.ProductId)).ToListAsync();
        var sale = new SaleEntity { RequestId = request.RequestId, PaymentMethod = request.PaymentMethod };
        var categories = new Dictionary<int, int>();
        foreach (var item in request.Items)
        {
            var product = products.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (product == null || !product.IsActive) throw new BusinessRuleException("A product is missing or inactive.");
            var stock = inventory.SingleOrDefault(i => i.ProductId == product.ProductId);
            if (stock == null || stock.Available < item.Quantity)
                throw new BusinessRuleException($"Not enough stock for {product.Name}. Available: {stock?.Available ?? 0}.");
            categories.Add(product.ProductId, product.CategoryId);
            sale.Items.Add(new SaleItemEntity
            {
                ProductId = product.ProductId, ProductName = product.Name, Sku = product.Sku,
                Barcode = product.Barcode, Quantity = item.Quantity, UnitPrice = product.Price, TaxRate = product.TaxRate
            });
        }

        CouponEntity? coupon = null;
        if (!string.IsNullOrWhiteSpace(request.PromotionCode))
        {
            string code = request.PromotionCode.Trim().ToUpperInvariant();
            coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code.ToUpper() == code && c.IsActive && c.ExpiresAt >= DateTime.UtcNow);
            if (coupon == null) throw new BusinessRuleException("Invalid, inactive or expired promotion code.");
            sale.PromotionCode = coupon.Code;
        }
        var deals = await _context.Deals.Where(d => d.IsActive).ToListAsync();
        SaleCalculator.Calculate(sale, coupon, deals, categories);
        return sale;
    }

    public async Task<SaleDto> QuoteAsync(CheckoutRequestDto request) => ToDto(await BuildSaleAsync(request));

    public async Task<SaleDto> CheckoutAsync(CheckoutRequestDto request, CheckoutType type, string? cashierId, string? cashierName)
    {
        if (request.RequestId == Guid.Empty) throw new BusinessRuleException("Checkout reference is required. Reload the checkout page.");
        if (!Enum.IsDefined(request.PaymentMethod)) throw new BusinessRuleException("Invalid payment method.");
        if (type == CheckoutType.Staff && string.IsNullOrWhiteSpace(cashierId))
            throw new BusinessRuleException("Sign in as a cashier first.");

        // Save the sale and stock together, same transaction as our original project
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var previous = await SalesQuery().FirstOrDefaultAsync(s => s.RequestId == request.RequestId);
        if (previous != null)
        {
            if (previous.CheckoutType != type || previous.CashierUserId != cashierId)
                throw new BusinessRuleException("This checkout reference was already used.");
            return ToDto(previous); // A retry must not charge or reduce stock twice
        }

        var sale = await BuildSaleAsync(request);
        sale.CheckoutType = type;
        sale.CashierUserId = type == CheckoutType.Staff ? cashierId : null;
        sale.CashierName = type == CheckoutType.Staff ? cashierName ?? "Cashier" : "Self-checkout";
        sale.ReceiptNumber = "SF-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

        if (request.PaymentMethod == PaymentMethod.Cash)
        {
            if (type == CheckoutType.SelfCheckout) throw new BusinessRuleException("Cash is only available at staff checkout.");
            if (request.CashReceived == null || request.CashReceived < sale.Total || request.CashReceived > 99999999.99m ||
                SaleCalculator.Money(request.CashReceived.Value) != request.CashReceived.Value)
                throw new BusinessRuleException("Enter enough cash to cover the total, using at most two decimal places.");
            sale.CashReceived = request.CashReceived;
            sale.ChangeDue = request.CashReceived - sale.Total;
        }
        else if (request.PaymentMethod == PaymentMethod.GiftCard)
            throw new BusinessRuleException("Gift card payments are not available yet.");
        else if (request.TestCardCode != "TEST1234")
            throw new BusinessRuleException("Card simulation declined. Use test code TEST1234.");

        foreach (var line in sale.Items)
        {
            var stock = await _context.Inventory.SingleAsync(i => i.ProductId == line.ProductId);
            stock.OnHand -= line.Quantity;
            stock.LastUpdated = DateTime.UtcNow;
        }
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return ToDto(sale);
    }

    private IQueryable<SaleEntity> SalesQuery() => _context.Sales.Include(s => s.Items)
        .Include(s => s.Refunds).ThenInclude(r => r.Items).ThenInclude(i => i.SaleItem);

    public async Task<List<SaleDto>> GetAllAsync(string? search)
    {
        var query = SalesQuery().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.ReceiptNumber.Contains(search) || s.CashierName.Contains(search));
        var sales = await query.OrderByDescending(s => s.SaleDate).Take(200).ToListAsync();
        var result = sales.Select(ToDto).ToList();
        foreach (var sale in result) sale.ReceiptToken = Guid.Empty;
        return result;
    }

    public async Task<SaleDto?> GetByIdAsync(int id, Guid? receiptToken, bool isStaff)
    {
        var sale = await SalesQuery().AsNoTracking().FirstOrDefaultAsync(s => s.SaleId == id);
        if (sale == null || (!isStaff && (!receiptToken.HasValue || receiptToken.Value == Guid.Empty || receiptToken != sale.ReceiptToken))) return null;
        return ToDto(sale);
    }

    public async Task<RefundDto> RequestRefundAsync(int saleId, RefundRequestDto request, string userId, string name)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length > 250)
            throw new BusinessRuleException("Enter a refund reason (up to 250 characters).");
        if (request.Items == null || request.Items.Any(i => i.Quantity < 0)) throw new BusinessRuleException("Invalid return quantities.");
        var selected = request.Items.Where(i => i.Quantity > 0).ToList();
        if (selected.Count == 0 || selected.Select(i => i.SaleItemId).Distinct().Count() != selected.Count)
            throw new BusinessRuleException("Select quantities to return, without duplicate sale items.");

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var sale = await SalesQuery().FirstOrDefaultAsync(s => s.SaleId == saleId)
            ?? throw new NotFoundException("Sale", saleId);
        if (sale.Refunds.Any(r => r.Status == "Pending"))
            throw new BusinessRuleException("This receipt already has a pending refund. Review it before requesting another.");

        var refund = new RefundEntity
        {
            SaleId = saleId, Sale = sale, Reason = request.Reason.Trim(), RequestedByUserId = userId,
            RequestedBy = name, PaymentMethod = sale.PaymentMethod
        };
        foreach (var item in selected)
        {
            var original = sale.Items.FirstOrDefault(i => i.SaleItemId == item.SaleItemId)
                ?? throw new BusinessRuleException("The selected item is not on this receipt.");
            int returned = sale.Refunds.Where(r => r.Status == "Approved").SelectMany(r => r.Items)
                .Where(i => i.SaleItemId == original.SaleItemId).Sum(i => i.Quantity);
            if (item.Quantity > original.Quantity - returned)
                throw new BusinessRuleException($"Cannot return more than {original.Quantity - returned} of {original.ProductName}.");
            // Use original price, discount and tax. Todays product price is irrelevant
            decimal net = SaleCalculator.RefundPart(original.LineTotal, original.Quantity, returned, item.Quantity);
            decimal tax = SaleCalculator.RefundPart(original.TaxAmount, original.Quantity, returned, item.Quantity);
            refund.Items.Add(new RefundItemEntity
            {
                SaleItemId = original.SaleItemId, SaleItem = original, Quantity = item.Quantity,
                Restock = item.Restock, NetAmount = net, TaxAmount = tax, Total = net + tax
            });
        }
        refund.NetAmount = refund.Items.Sum(i => i.NetAmount);
        refund.TaxAmount = refund.Items.Sum(i => i.TaxAmount);
        refund.Total = refund.NetAmount + refund.TaxAmount;
        _context.Refunds.Add(refund);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return ToRefundDto(refund);
    }

    public async Task<List<RefundDto>> GetRefundsAsync()
    {
        var refunds = await _context.Refunds.AsNoTracking().Include(r => r.Sale)
            .Include(r => r.Items).ThenInclude(i => i.SaleItem)
            .OrderByDescending(r => r.RequestedAt).Take(200).ToListAsync();
        return refunds.Select(ToRefundDto).ToList();
    }

    public async Task<RefundDto> ReviewRefundAsync(int refundId, bool approve, string userId, string name)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var refund = await _context.Refunds.Include(r => r.Sale).Include(r => r.Items).ThenInclude(i => i.SaleItem)
            .FirstOrDefaultAsync(r => r.RefundId == refundId) ?? throw new NotFoundException("Refund", refundId);
        if (refund.Status != "Pending") throw new BusinessRuleException("This refund has already been reviewed.");

        if (approve)
        {
            foreach (var item in refund.Items)
            {
                int returned = await _context.RefundItems.Where(i => i.SaleItemId == item.SaleItemId && i.Refund.Status == "Approved")
                    .SumAsync(i => i.Quantity);
                if (returned + item.Quantity > item.SaleItem.Quantity)
                    throw new BusinessRuleException("A return quantity is larger than the remaining purchased quantity.");
                if (item.Restock)
                {
                    var stock = await _context.Inventory.SingleOrDefaultAsync(i => i.ProductId == item.SaleItem.ProductId);
                    if (stock == null) throw new BusinessRuleException("Restore this product's inventory record before approving restock.");
                    stock.OnHand += item.Quantity;
                    stock.LastUpdated = DateTime.UtcNow;
                }
            }
        }
        refund.Status = approve ? "Approved" : "Rejected";
        refund.ReviewedByUserId = userId;
        refund.ReviewedBy = name;
        refund.ReviewedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return ToRefundDto(refund);
    }

    private static SaleDto ToDto(SaleEntity sale) => new()
    {
        SaleId = sale.SaleId, ReceiptNumber = sale.ReceiptNumber, ReceiptToken = sale.ReceiptToken,
        SaleDate = sale.SaleDate, CheckoutType = sale.CheckoutType, CashierName = sale.CashierName,
        PaymentMethod = sale.PaymentMethod, CashReceived = sale.CashReceived, ChangeDue = sale.ChangeDue,
        PromotionCode = sale.PromotionCode, Subtotal = sale.Subtotal, DiscountTotal = sale.DiscountTotal,
        TaxTotal = sale.TaxTotal, Total = sale.Total,
        RefundedTotal = sale.Refunds.Where(r => r.Status == "Approved").Sum(r => r.Total),
        Items = sale.Items.Select(i => new SaleItemDto
        {
            SaleItemId = i.SaleItemId, ProductId = i.ProductId, ProductName = i.ProductName, Sku = i.Sku,
            Barcode = i.Barcode, Quantity = i.Quantity, UnitPrice = i.UnitPrice, TaxRate = i.TaxRate,
            DiscountAmount = i.DiscountAmount, TaxAmount = i.TaxAmount, LineTotal = i.LineTotal,
            RefundedQuantity = sale.Refunds.Where(r => r.Status == "Approved").SelectMany(r => r.Items).Where(r => r.SaleItemId == i.SaleItemId).Sum(r => r.Quantity),
            PendingQuantity = sale.Refunds.Where(r => r.Status == "Pending").SelectMany(r => r.Items).Where(r => r.SaleItemId == i.SaleItemId).Sum(r => r.Quantity)
        }).ToList(),
        Refunds = sale.Refunds.Select(ToRefundDto).ToList()
    };

    private static RefundDto ToRefundDto(RefundEntity refund) => new()
    {
        RefundId = refund.RefundId, SaleId = refund.SaleId, ReceiptNumber = refund.Sale?.ReceiptNumber ?? "",
        Status = refund.Status, Reason = refund.Reason, RequestedBy = refund.RequestedBy, RequestedAt = refund.RequestedAt,
        ReviewedBy = refund.ReviewedBy, ReviewedAt = refund.ReviewedAt, PaymentMethod = refund.PaymentMethod,
        NetAmount = refund.NetAmount, TaxAmount = refund.TaxAmount, Total = refund.Total,
        Items = refund.Items.Select(i => new RefundItemDto
        {
            ProductName = i.SaleItem?.ProductName ?? "", Quantity = i.Quantity, Restock = i.Restock,
            NetAmount = i.NetAmount, TaxAmount = i.TaxAmount, Total = i.Total
        }).ToList()
    };
}

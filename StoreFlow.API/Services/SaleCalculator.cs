using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;

namespace StoreFlow.API.Services;

// Only calculations here. SaleService loads the prices from our database
public static class SaleCalculator
{
    public static decimal Money(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    public static void Calculate(SaleEntity sale, CouponEntity? coupon, List<DealEntity> deals, Dictionary<int, int> categories)
    {
        foreach (var item in sale.Items)
        {
            if (item.UnitPrice < 0 || item.TaxRate < 0 || item.TaxRate > 100)
                throw new BusinessRuleException("A product has an invalid price or tax rate. Ask a manager to fix it.");
            item.DiscountAmount = 0;
        }

        if (coupon != null)
        {
            var eligible = sale.Items.Where(i =>
                (!coupon.ProductId.HasValue || coupon.ProductId == i.ProductId) &&
                (!coupon.CategoryId.HasValue || coupon.CategoryId == categories[i.ProductId])).ToList();
            if (eligible.Count == 0) throw new BusinessRuleException("This promotion does not apply to the selected products.");
            bool percent = coupon.DiscountType.Equals("Percent", StringComparison.OrdinalIgnoreCase);
            bool fixedAmount = coupon.DiscountType.Equals("Fixed", StringComparison.OrdinalIgnoreCase);
            if ((!percent && !fixedAmount) || coupon.DiscountValue <= 0 || (percent && coupon.DiscountValue > 100))
                throw new BusinessRuleException("This promotion has an invalid discount.");

            decimal gross = eligible.Sum(i => i.UnitPrice * i.Quantity);
            decimal discount = percent ? Money(gross * coupon.DiscountValue / 100) : Math.Min(gross, coupon.DiscountValue);
            // Share the discount in cents. Last item gets the remaining cents
            decimal remainingDiscount = discount;
            decimal remainingGross = gross;
            foreach (var item in eligible)
            {
                decimal lineGross = item.UnitPrice * item.Quantity;
                item.DiscountAmount = remainingGross == 0 ? 0 : Math.Min(lineGross, Money(remainingDiscount * lineGross / remainingGross));
                remainingDiscount -= item.DiscountAmount;
                remainingGross -= lineGross;
            }
        }
        else
        {
            foreach (var item in sale.Items)
            {
                var best = deals.Where(d => d.IsActive && d.DiscountPercent > 0 &&
                    (!d.ProductId.HasValue || d.ProductId == item.ProductId) &&
                    (!d.CategoryId.HasValue || d.CategoryId == categories[item.ProductId]))
                    .OrderByDescending(d => d.DiscountPercent).FirstOrDefault();
                if (best != null)
                {
                    if (best.DiscountPercent > 100) throw new BusinessRuleException("An automatic deal exceeds 100%.");
                    item.DiscountAmount = Money(item.UnitPrice * item.Quantity * best.DiscountPercent / 100);
                }
            }
        }

        foreach (var item in sale.Items)
        {
            item.LineTotal = item.UnitPrice * item.Quantity - item.DiscountAmount;
            item.TaxAmount = Money(item.LineTotal * item.TaxRate / 100);
        }
        sale.Subtotal = sale.Items.Sum(i => i.UnitPrice * i.Quantity);
        sale.DiscountTotal = sale.Items.Sum(i => i.DiscountAmount);
        sale.TaxTotal = sale.Items.Sum(i => i.TaxAmount);
        sale.Total = sale.Subtotal - sale.DiscountTotal + sale.TaxTotal;
    }

    // Cumulative rounding makes the final refund match the original receipt exactly
    public static decimal RefundPart(decimal original, int sold, int alreadyReturned, int returning)
        => Money(original * (alreadyReturned + returning) / sold) - Money(original * alreadyReturned / sold);
}

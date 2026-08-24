using System.Globalization;

namespace src;

public sealed class BillingReportGenerator
{
    public BillingReport Generate(BillingReportRequest request)
    {
        var calculatedLines = request.LineItems
            .Where(item => item.Quantity > 0)
            .Select(item => new CalculatedLine(
                item.Code,
                item.CategoryCode,
                item.Quantity,
                Round(item.Quantity * item.UnitPrice, request.RoundingMode)))
            .ToList();

        var subtotal = calculatedLines.Sum(line => line.Amount);

        var discountRate = request.MemberTier switch
        {
            MemberTier.Gold => 0.06m,
            MemberTier.Silver => 0.02m,
            _ => 0m,
        };
        var discount = Round(
            subtotal * discountRate,
            request.RoundingMode);
        var amountAfterDiscount = subtotal - discount;

        var serviceFee = request.IncludeServiceFee
            ? Round(amountAfterDiscount * request.ServiceFeeRate,
                request.RoundingMode)
            : 0m;
        var taxableAmount = amountAfterDiscount + serviceFee;
        var tax = request.TaxMode switch
        {
            TaxMode.Exclusive => Round(
                taxableAmount * request.TaxRate,
                request.RoundingMode),
            TaxMode.Inclusive => Round(
                taxableAmount - taxableAmount / (1 + request.TaxRate),
                request.RoundingMode),
            _ => 0m,
        };
        var total = request.TaxMode == TaxMode.Exclusive
            ? taxableAmount + tax
            : taxableAmount;

        var periodEnd = DateOnly.ParseExact(
                $"{request.Period}-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture)
            .AddMonths(1)
            .AddDays(-1);

        var dueDate = periodEnd.AddDays(request.PaymentTermDays);
        var entries = BuildEntries(
            calculatedLines,
            request,
            discount,
            serviceFee,
            tax);

        return new BillingReport
        {
            ReportId = Guid.NewGuid(),
            GeneratedAt = TimeZoneInfo.ConvertTime(
                TimeProvider.System.GetUtcNow(),
                TimeZoneInfo.FindSystemTimeZoneById(request.TimeZone)),
            DueDate = dueDate,
            Total = total,
            Entries = entries,
        };
    }

    private static IReadOnlyList<BillingReportEntry> BuildEntries(
        IReadOnlyList<CalculatedLine> source,
        BillingReportRequest request,
        decimal discount,
        decimal serviceFee,
        decimal tax)
    {
        var entries = new List<BillingReportEntry>();

        if (request.ShowItemizedBreakdown)
        {
            if (!request.GroupItemsByCategory)
            {
                entries.AddRange(source.Select(line =>
                    new BillingReportEntry(
                        ReportEntryType.Category,
                        line.Code,
                        line.Quantity,
                        line.Amount)));
            }
            else
            {
                entries.AddRange(source
                    .GroupBy(line => line.CategoryCode)
                    .OrderBy(group => group.Key)
                    .Select(group => new BillingReportEntry(
                        ReportEntryType.Category,
                        group.Key,
                        group.Sum(line => line.Quantity),
                        group.Sum(line => line.Amount))));
            }
        }

        if (discount > 0)
        {
            entries.Add(new BillingReportEntry(
                ReportEntryType.Discount,
                request.MemberTier == MemberTier.Gold
                    ? "DISCOUNT_GOLD"
                    : "DISCOUNT_SILVER",
                1,
                -discount));
        }

        if (request.IncludeServiceFee)
        {
            entries.Add(new BillingReportEntry(
                ReportEntryType.ServiceFee,
                "SERVICE_FEE",
                1,
                serviceFee));
        }

        if (request.TaxMode != TaxMode.None)
        {
            entries.Add(new BillingReportEntry(
                ReportEntryType.Tax,
                request.TaxMode == TaxMode.Exclusive
                    ? "TAX_EXCLUSIVE"
                    : "TAX_INCLUSIVE",
                1,
                tax));
        }

        return entries;
    }

    private static decimal Round(decimal value, RoundingMode mode) =>
        Math.Round(
            value,
            decimals: 0,
            mode == RoundingMode.HalfUp
                ? MidpointRounding.AwayFromZero
                : MidpointRounding.ToEven);

    private sealed record CalculatedLine(
        string Code,
        string CategoryCode,
        int Quantity,
        decimal Amount);
}

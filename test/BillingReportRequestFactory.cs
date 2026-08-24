using src;

namespace test;

public static class BillingReportRequestFactory
{
    public static BillingReportRequest Create(
        MemberTier memberTier,
        TaxMode taxMode,
        bool includeServiceFee,
        BreakdownMode breakdownMode,
        RoundingMode roundingMode,
        int paymentTermDays) =>
        new()
        {
            TenantId = "TW-01",
            TenantName = "臺灣營運中心",
            AccountId = "C-1048",
            AccountName = "新城會議中心",
            TaxId = "54321098",
            BillingEmail = "billing@newcity.example",
            BillingAddress = "臺北市信義區信義路五段 7 號",
            Period = "2026-07",
            MemberTier = memberTier,
            Currency = "TWD",
            Locale = "zh-TW",
            TimeZone = "Asia/Taipei",
            TaxMode = taxMode,
            TaxRate = 0.05m,
            IncludeServiceFee = includeServiceFee,
            ServiceFeeRate = 0.06m,
            ShowItemizedBreakdown = breakdownMode != BreakdownMode.Hidden,
            GroupItemsByCategory = breakdownMode == BreakdownMode.Grouped,
            RoundingMode = roundingMode,
            PaymentMethod = PaymentMethod.BankTransfer,
            PaymentTermDays = paymentTermDays,
            PurchaseOrderNo = "PO-202607-0188",
            RequestedBy = "finance-batch",
            LineItems =
            [
                new BillingLineRequest
                {
                    Code = "VENUE-AM",
                    CategoryCode = "VENUE",
                    CategoryName = "場地",
                    Description = "大型會議室上午場",
                    Quantity = 1,
                    UnitPrice = 6_000m,
                },
                new BillingLineRequest
                {
                    Code = "VENUE-PM",
                    CategoryCode = "VENUE",
                    CategoryName = "場地",
                    Description = "大型會議室下午場",
                    Quantity = 1,
                    UnitPrice = 5_000m,
                },
                new BillingLineRequest
                {
                    Code = "ROUNDING",
                    CategoryCode = "EXTRA",
                    CategoryName = "附加",
                    Description = "捨入測試項目",
                    Quantity = 20,
                    UnitPrice = 100.5m,
                },
                new BillingLineRequest
                {
                    Code = "IGNORED",
                    CategoryCode = "EXTRA",
                    CategoryName = "附加",
                    Description = "零數量應被忽略",
                    Quantity = 0,
                    UnitPrice = 500m,
                },
            ],
        };
}

namespace src;

public sealed class BillingReportRequest
{
    public string TenantId { get; init; } = string.Empty;
    public string TenantName { get; init; } = string.Empty;
    public string AccountId { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public string TaxId { get; init; } = string.Empty;
    public string BillingEmail { get; init; } = string.Empty;
    public string BillingAddress { get; init; } = string.Empty;
    public string Period { get; init; } = string.Empty;
    public MemberTier MemberTier { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string Locale { get; init; } = string.Empty;
    public string TimeZone { get; init; } = string.Empty;
    public TaxMode TaxMode { get; init; }
    public decimal TaxRate { get; init; }
    public bool IncludeServiceFee { get; init; }
    public decimal ServiceFeeRate { get; init; }
    public bool ShowItemizedBreakdown { get; init; }
    public bool GroupItemsByCategory { get; init; }
    public RoundingMode RoundingMode { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public int PaymentTermDays { get; init; }
    public string PurchaseOrderNo { get; init; } = string.Empty;
    public string RequestedBy { get; init; } = string.Empty;
    public IReadOnlyList<BillingLineRequest> LineItems { get; init; } = [];
}

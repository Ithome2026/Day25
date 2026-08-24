namespace src;

public sealed record BillingReportEntry(
    ReportEntryType Type,
    string Code,
    int Quantity,
    decimal Amount);

using src;

namespace test;

public sealed record BillingReportApproval(
    DateOnly DueDate,
    decimal Total,
    IReadOnlyList<BillingReportEntry> Entries);

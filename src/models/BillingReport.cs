namespace src;

public sealed class BillingReport
{
    public Guid ReportId { get; init; }
    public DateTimeOffset GeneratedAt { get; init; }
    public DateOnly DueDate { get; init; }
    public decimal Total { get; init; }
    public required IReadOnlyList<BillingReportEntry> Entries { get; init; }
}

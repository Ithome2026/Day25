using System.Text.Json;
using System.Text.Json.Serialization;
using ApprovalTests.Combinations;
using ApprovalTests.Reporters;
using src;

namespace test;

[UseReporter(typeof(DiffReporter))]
public class BillingReportGeneratorTests
{
    private static readonly JsonSerializerOptions ApprovalJson = new()
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly BillingReportGenerator _generator = new();

    [Fact]
    public void 產生會員對帳報表_驗證代表性輸入組合()
    {
        CombinationApprovals.VerifyAllCombinations(
            GenerateReportJson,
            [MemberTier.Silver, MemberTier.Gold],
            [TaxMode.None, TaxMode.Inclusive, TaxMode.Exclusive],
            [false, true],
            [BreakdownMode.Hidden, BreakdownMode.Itemized, BreakdownMode.Grouped],
            [RoundingMode.HalfUp, RoundingMode.ToEven],
            [15, 30]);
    }

    private string GenerateReportJson(
        MemberTier memberTier,
        TaxMode taxMode,
        bool includeServiceFee,
        BreakdownMode breakdownMode,
        RoundingMode roundingMode,
        int paymentTermDays)
    {
        var request = BillingReportRequestFactory.Create(
            memberTier, taxMode, includeServiceFee,
            breakdownMode, roundingMode, paymentTermDays);

        var report = _generator.Generate(request);

        return JsonSerializer.Serialize(ToApproval(report), ApprovalJson);
    }

    private static BillingReportApproval ToApproval(BillingReport report) =>
        new(report.DueDate, report.Total, report.Entries);
}

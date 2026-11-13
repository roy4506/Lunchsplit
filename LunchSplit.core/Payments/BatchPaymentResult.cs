
namespace LunchSplit.core.Payments;

/// <summary>
/// Summarizes the outcome of multiple payment attempts.
/// </summary>
public record BatchPaymentResult(
    IReadOnlyList<PaymentResult> Results)
{
    public int SuccessCount =>
        Results.Count(result => result.IsSuccess);

    public int FailureCount =>
        Results.Count(result => !result.IsSuccess);
}

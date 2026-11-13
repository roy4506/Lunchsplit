
namespace LunchSplit.core.Payments;

/// <summary>
/// Represents the result returned by a payment processor.
/// </summary>
public record PaymentResult(
    bool IsSuccess,
    string? TransactionId = null,
    string? ErrorCode = null,
    int? HttpStatusCode = null,
    string? GatewayErrorCode = null
);

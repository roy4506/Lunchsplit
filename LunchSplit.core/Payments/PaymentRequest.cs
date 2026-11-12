
namespace LunchSplit.core.Payments;

/// <summary>
/// Represents a payment request for an attendee.
/// </summary>
public record PaymentRequest(
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    string CardNonce
);


namespace LunchSplit.core.Payments;

/// <summary>
/// Contains the information required for a payment.
/// </summary>
public record PaymentRequest(
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    string CardNonce
);

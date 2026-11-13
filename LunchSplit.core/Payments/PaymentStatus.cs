
namespace LunchSplit.core.Payments;

/// <summary>
/// Possible statuses of a payment transaction.
/// </summary>
public enum PaymentStatus
{
    UNKNOWN,
    PENDING,
    APPROVED,
    COMPLETED,
    CANCELED,
    FAILED
}

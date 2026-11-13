
namespace LunchSplit.core.Payments;

/// <summary>
/// Represents a network failure or timeout while processing payment.
/// </summary>
public class PaymentGatewayTimeoutException : Exception
{
    public PaymentGatewayTimeoutException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}

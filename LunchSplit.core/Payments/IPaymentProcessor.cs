
namespace LunchSplit.core.Payments;

/// <summary>
/// Defines the operations supported by a payment processor.
/// </summary>
public interface IPaymentProcessor
{
    Task<PaymentResult> ProcessPaymentAsync(
        PaymentRequest request);

    Task<PaymentStatus> GetTransactionStatusAsync(
        string transactionId);
}

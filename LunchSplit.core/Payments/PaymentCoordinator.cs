
namespace LunchSplit.core.Payments;

/// <summary>
/// Validates and coordinates payment processing.
/// </summary>
public class PaymentCoordinator
{
    private readonly IPaymentProcessor processor;

    public PaymentCoordinator(IPaymentProcessor processor)
    {
        this.processor = processor ??
            throw new ArgumentNullException(nameof(processor));
    }

    /// <summary>
    /// Processes a single payment after validating its amount.
    /// </summary>
    public async Task<PaymentResult> PayAsync(
        PaymentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Amount <= 0m)
        {
            return new PaymentResult(
                false,
                ErrorCode: "INVALID_AMOUNT");
        }

        try
        {
            return await processor.ProcessPaymentAsync(request);
        }
        catch (HttpRequestException ex)
        {
            throw new PaymentGatewayTimeoutException(
                "The payment gateway could not be reached.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new PaymentGatewayTimeoutException(
                "The payment gateway request timed out.", ex);
        }
    }

    /// <summary>
    /// Processes attendee payments and collects their results.
    /// </summary>
    public async Task<BatchPaymentResult> PayBatchAsync(
        IReadOnlyList<PaymentRequest> requests)
    {
        ArgumentNullException.ThrowIfNull(requests);

        var results = new List<PaymentResult>();

        foreach (var request in requests)
        {
            results.Add(await PayAsync(request));
        }

        return new BatchPaymentResult(results.AsReadOnly());
    }
}

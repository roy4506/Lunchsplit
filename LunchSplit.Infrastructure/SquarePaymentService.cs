
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using LunchSplit.core.Payments;
using Square;
using DomainPaymentStatus = LunchSplit.core.Payments.PaymentStatus;


namespace LunchSplit.Infrastructure;

/// <summary>
/// Handles payment processing through the Square Sandbox API.
/// Implements IPaymentProcessor to keep Square separate
/// from the core LunchSplit business logic.
/// </summary>
public class SquarePaymentService : IPaymentProcessor, IDisposable
{
    private readonly SquareClient client;
    private readonly HttpClient httpClient;
    private readonly string locationId;

    /// <summary>
    /// Initializes the Square Sandbox payment service.
    /// </summary>
    public SquarePaymentService(string accessToken, string locationId)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            throw new ArgumentException(
                "Access token is required.", nameof(accessToken));

        if (string.IsNullOrWhiteSpace(locationId))
            throw new ArgumentException(
                "Location ID is required.", nameof(locationId));

        this.locationId = locationId;

        // Prevent API requests from hanging indefinitely.
        httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        // Configure Square to use Sandbox rather than production.
        client = new SquareClient(accessToken, new ClientOptions
        {
            BaseUrl = SquareEnvironment.Sandbox,
            HttpClient = httpClient,
            Timeout = TimeSpan.FromSeconds(5),
            MaxRetries = 0
        });
    }

    /// <summary>
    /// Processes a payment using the Square Sandbox gateway.
    /// </summary>
    public async Task<PaymentResult> ProcessPaymentAsync(
        PaymentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Reject zero, negative, and invalid decimal amounts.
        if (request.Amount <= 0m ||
            decimal.Round(request.Amount, 2) != request.Amount)
        {
            return new PaymentResult(
                false,
                ErrorCode: "INVALID_AMOUNT");
        }

        // Square requires monetary amounts in the smallest
        // currency unit, such as cents for CAD.
        long amountInCents = checked(
            (long)(request.Amount * 100m));

        var squareRequest = new Square.Payments.CreatePaymentRequest
        {
            SourceId = request.CardNonce,
            IdempotencyKey = request.IdempotencyKey,

            AmountMoney = new Money
            {
                Amount = amountInCents,
                Currency = Currency.FromCustom(request.Currency)
            },

            LocationId = locationId,
            Autocomplete = true
        };

        try
        {
            // Send the payment request to Square Sandbox.
            var response = await client.Payments.CreateAsync(
                squareRequest);

            var payment = response.Payment;

            if (payment == null ||
                string.IsNullOrWhiteSpace(payment.Id))
            {
                return new PaymentResult(
                    false,
                    ErrorCode: "MISSING_PAYMENT");
            }

            string status = payment.Status?.ToString() ?? "";

            bool success =
                status == "COMPLETED" ||
                status == "APPROVED";

            return new PaymentResult(
                success,
                payment.Id,
                success ? null : status);
        }
        catch (SquareApiException exception)
        {
            // Retrieve the original Square error code.
            string? code = exception.Errors
                .FirstOrDefault()?.Code.ToString();

            // Handle declined card transactions.
            if (code == "GENERIC_DECLINE" ||
                code == "CARD_DECLINED")
            {
                return new PaymentResult(
                    false,
                    ErrorCode: "CARD_DECLINED",
                    HttpStatusCode: exception.StatusCode,
                    GatewayErrorCode: code);
            }

            // Handle invalid currency and other HTTP 400 errors.
            if (exception.StatusCode == 400)
            {
                return new PaymentResult(
                    false,
                    ErrorCode: code ?? "BAD_REQUEST",
                    HttpStatusCode: exception.StatusCode,
                    GatewayErrorCode: code);
            }

            // Allow unexpected gateway errors to propagate.
            throw;
        }
    }

    /// <summary>
    /// Retrieves the current status of an existing transaction.
    /// </summary>
    public async Task<DomainPaymentStatus> GetTransactionStatusAsync(
        string transactionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId);


        var response = await client.Payments.GetAsync(
            new Square.Payments.GetPaymentsRequest
            {
                PaymentId = transactionId
            });



        string? status = response.Payment?.Status?.ToString();

        if (Enum.TryParse<DomainPaymentStatus>(
            status, out var paymentStatus))
        {
            return paymentStatus;
        }

        return DomainPaymentStatus.UNKNOWN;
    }

    /// <summary>
    /// Releases the HTTP resources used by this service.
    /// </summary>
    public void Dispose()
    {
        httpClient.Dispose();
    }
}

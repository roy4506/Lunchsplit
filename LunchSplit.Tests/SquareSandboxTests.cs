
using System;
using System.Threading.Tasks;
using LunchSplit.core.Payments;
using LunchSplit.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LunchSplit.Tests;

[TestClass]
public class SquareSandboxTests
{
    private SquarePaymentService service = null!;

    [TestInitialize]
    public void Setup()
    {
        string? token = Environment.GetEnvironmentVariable(
            "SQUARE_SANDBOX_ACCESS_TOKEN");

        string? locationId = Environment.GetEnvironmentVariable(
            "SQUARE_SANDBOX_LOCATION_ID");

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(locationId))
        {
            Assert.Inconclusive(
                "Square Sandbox credentials are not configured.");
        }

        service = new SquarePaymentService(token!, locationId!);
    }

    [TestCleanup]
    public void Cleanup()
    {
        service?.Dispose();
    }

    private static PaymentRequest CreateRequest(
        decimal amount,
        string nonce = "cnon:card-nonce-ok",
        string currency = "CAD")
    {
        return new PaymentRequest(
            amount,
            currency,
            Guid.NewGuid().ToString(),
            nonce);
    }

    // M3-01: Successful Square Sandbox payment
    [TestMethod]
    public async Task M3_01_ValidPayment_Succeeds()
    {
        var result = await service.ProcessPaymentAsync(
            CreateRequest(10.00m));


        Assert.IsTrue(
            result.IsSuccess,
            $"Payment failed. ErrorCode: {result.ErrorCode}, " +
            $"HTTP Status: {result.HttpStatusCode}, " +
            $"Gateway Error: {result.GatewayErrorCode}"
        );

        Assert.IsFalse(
            string.IsNullOrWhiteSpace(result.TransactionId)
        );

      
    }

    // M3-02: Square declines a test card
    [TestMethod]
    public async Task M3_02_DeclinedCard_ReturnsFailure()
    {
        var result = await service.ProcessPaymentAsync(
            CreateRequest(
                10.00m,
                "cnon:card-nonce-declined"));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("CARD_DECLINED", result.ErrorCode);
    }

    // M3-08: Reject a zero-dollar payment
    [TestMethod]
    public async Task M3_08_ZeroAmount_IsRejected()
    {
        var result = await service.ProcessPaymentAsync(
            CreateRequest(0m));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("INVALID_AMOUNT", result.ErrorCode);
    }

    // M3-09: Reject amounts with fractional cents
    [TestMethod]
    public async Task M3_09_InvalidPrecision_IsRejected()
    {
        var result = await service.ProcessPaymentAsync(
            CreateRequest(10.999m));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("INVALID_AMOUNT", result.ErrorCode);
    }

    // M3-10: Retrieve a completed transaction
    [TestMethod]
    public async Task M3_10_TransactionStatus_IsCompleted()
    {
        var payment = await service.ProcessPaymentAsync(
            CreateRequest(12.00m));

        Assert.IsTrue(payment.IsSuccess);
        Assert.IsFalse(
            string.IsNullOrWhiteSpace(payment.TransactionId));

        var status = await service.GetTransactionStatusAsync(
            payment.TransactionId!);

        Assert.AreEqual(PaymentStatus.COMPLETED, status);
    }
}

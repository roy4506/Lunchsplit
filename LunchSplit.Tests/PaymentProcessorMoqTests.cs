
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using LunchSplit.core.Payments;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace LunchSplit.Tests;

[TestClass]
public class PaymentProcessorMoqTests
{
    private Mock<IPaymentProcessor> mockProcessor = null!;
    private PaymentCoordinator coordinator = null!;

    [TestInitialize]
    public void Setup()
    {
        mockProcessor = new Mock<IPaymentProcessor>();
        coordinator = new PaymentCoordinator(mockProcessor.Object);
    }

    // M3-03: Reject a zero-dollar payment.
    [TestMethod]
    public async Task M3_03_ZeroAmount_IsRejected()
    {
        var request = new PaymentRequest(
            0m, "USD", Guid.NewGuid().ToString(), "nonce");

        var result = await coordinator.PayAsync(request);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("INVALID_AMOUNT", result.ErrorCode);

        mockProcessor.Verify(
            p => p.ProcessPaymentAsync(It.IsAny<PaymentRequest>()),
            Times.Never);
    }

    // M3-04: Verify four successful split payments.
    [TestMethod]
    public async Task M3_04_FourPersonSplit_AllSucceed()
    {
        mockProcessor
            .Setup(p => p.ProcessPaymentAsync(
                It.IsAny<PaymentRequest>()))
            .ReturnsAsync(new PaymentResult(true, "txn123"));

        var requests = new List<PaymentRequest>();

        for (int i = 0; i < 4; i++)
        {
            requests.Add(new PaymentRequest(
                25m, "USD", Guid.NewGuid().ToString(), "nonce"));
        }

        var result = await coordinator.PayBatchAsync(requests);

        Assert.AreEqual(4, result.SuccessCount);
        Assert.AreEqual(0, result.FailureCount);

        mockProcessor.Verify(
            p => p.ProcessPaymentAsync(It.IsAny<PaymentRequest>()),
            Times.Exactly(4));
    }

    // M3-05: Handle a declined payment.
    [TestMethod]
    public async Task M3_05_DeclinedPayment_ReturnsFailure()
    {
        mockProcessor
            .Setup(p => p.ProcessPaymentAsync(
                It.IsAny<PaymentRequest>()))
            .ReturnsAsync(new PaymentResult(
                false, ErrorCode: "CARD_DECLINED"));

        var request = new PaymentRequest(
            20m, "USD", Guid.NewGuid().ToString(), "nonce");

        var result = await coordinator.PayAsync(request);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("CARD_DECLINED", result.ErrorCode);
    }

    // M3-06: Convert network failures into gateway timeout errors.
    [TestMethod]
    public async Task M3_06_GatewayTimeout_ThrowsCustomException()
    {
        mockProcessor
            .Setup(p => p.ProcessPaymentAsync(
                It.IsAny<PaymentRequest>()))
            .ThrowsAsync(new HttpRequestException("Gateway unavailable"));

        var request = new PaymentRequest(
            15m, "USD", Guid.NewGuid().ToString(), "nonce");

        await Assert.ThrowsExceptionAsync<PaymentGatewayTimeoutException>(
            async () => await coordinator.PayAsync(request));
    }

    // M3-07: Verify partial batch failure.
    [TestMethod]
    public async Task M3_07_PartialFailure_ReportsCorrectCounts()
    {
        int callCount = 0;

        mockProcessor
            .Setup(p => p.ProcessPaymentAsync(
                It.IsAny<PaymentRequest>()))
            .ReturnsAsync(() =>
            {
                callCount++;

                return callCount == 3
                    ? new PaymentResult(
                        false, ErrorCode: "CARD_DECLINED")
                    : new PaymentResult(true, $"txn{callCount}");
            });

        var requests = new List<PaymentRequest>();

        for (int i = 0; i < 4; i++)
        {
            requests.Add(new PaymentRequest(
                25m, "USD", Guid.NewGuid().ToString(), "nonce"));
        }

        var result = await coordinator.PayBatchAsync(requests);

        Assert.AreEqual(3, result.SuccessCount);
        Assert.AreEqual(1, result.FailureCount);
    }
}

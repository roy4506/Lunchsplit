using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LunchSplit.Tests
{
    [TestClass]
    public class FutureFeatureTests
    {
        [TestMethod]
        [Ignore("Pending future CSV receipt exporter implementation.")]
        public void Format_CsvReceiptExporter_MatchesSchema()
        {
            // Arrange
            string expectedHeader =
                "Name,Amount";

            // Act
            string actualCsv =
                string.Empty;

            // Assert
            Assert.AreEqual(
                expectedHeader,
                actualCsv);
        }

        [TestMethod]
        [Ignore("Pending future Stripe payment gateway implementation.")]
        public void CalculateShares_PaymentRequest_ValidatesStripeMock()
        {
            // Arrange
            bool expectedPaymentValidation =
                true;

            // Act
            bool actualPaymentValidation =
                false;

            // Assert
            Assert.AreEqual(
                expectedPaymentValidation,
                actualPaymentValidation);
        }
    }
}
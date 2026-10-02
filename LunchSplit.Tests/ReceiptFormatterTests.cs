using Microsoft.VisualStudio.TestTools.UnitTesting;
using LunchSplit.core;
using System.Collections.Generic;

namespace LunchSplit.Tests
{
    [TestClass]
    public class ReceiptFormatterTests
    {
        [TestMethod]
        public void Format_DefaultBillReceipt_ContainsLineItems()
        {
            // Arrange
            Bill bill =
                new Bill(
                    100m,
                    13m,
                    TipMode.Percent,
                    15m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true),
                new Attendee("Mary", 1, true)
            };

            List<Share> shares = new()
            {
                new Share("John", 64m),
                new Share("Mary", 64m)
            };

            ReceiptFormatter formatter =
                new ReceiptFormatter();

            // Act
            string result =
                formatter.Format(
                    bill,
                    attendees,
                    shares);

            // Assert
            StringAssert.Contains(
                result,
                "Subtotal: $100.00");

            StringAssert.Contains(
                result,
                "Tax: $13.00");

            StringAssert.Contains(
                result,
                "Tip: $15.00");

            StringAssert.Contains(
                result,
                "Grand Total: $128.00");

            StringAssert.Contains(
                result,
                "John: $64.00");

            StringAssert.Contains(
                result,
                "Mary: $64.00");
        }

        [TestMethod]
        public void Format_ReceiptOutput_ContainsRequiredMetadata()
        {
            // Arrange
            Bill bill =
                new Bill(
                    100m,
                    0m,
                    TipMode.None,
                    0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true)
            };

            List<Share> shares = new()
            {
                new Share("John", 100m)
            };

            ReceiptFormatter formatter =
                new ReceiptFormatter();

            // Act
            string result =
                formatter.Format(
                    bill,
                    attendees,
                    shares);

            // Assert
            StringAssert.Contains(
                result,
                "Student Name: Chinonso Nneji");

            StringAssert.Contains(
                result,
                "Date:");

            StringAssert.Contains(
                result,
                "Created:");
        }
    }
}
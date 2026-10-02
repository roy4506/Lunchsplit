using Microsoft.VisualStudio.TestTools.UnitTesting;
using LunchSplit.core;
using System.Collections.Generic;

namespace LunchSplit.Tests
{
    [TestClass]
    public class BillValidatorTests
    {
        [TestMethod]
        public void Validate_NegativeSubtotal_ReturnsInvalid()
        {
            // Arrange
            Bill bill = new Bill(-10m, 0m, TipMode.None, 0m);
            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true)
            };

            BillValidator validator = new BillValidator();

            // Act
            ValidationResult result =
                validator.Validate(bill, attendees);

            // Assert
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void Validate_NegativeTax_ReturnsInvalid()
        {
            // Arrange
            Bill bill = new Bill(100m, -5m, TipMode.None, 0m);
            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true)
            };

            BillValidator validator = new BillValidator();

            // Act
            ValidationResult result =
                validator.Validate(bill, attendees);

            // Assert
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void Validate_EmptyAttendees_ReturnsInvalid()
        {
            // Arrange
            Bill bill = new Bill(100m, 0m, TipMode.None, 0m);
            List<Attendee> attendees = new();

            BillValidator validator = new BillValidator();

            // Act
            ValidationResult result =
                validator.Validate(bill, attendees);

            // Assert
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void Validate_NegativeWeight_ReturnsInvalid()
        {
            // Arrange
            Bill bill = new Bill(100m, 0m, TipMode.None, 0m);
            List<Attendee> attendees = new()
            {
                new Attendee("John", -1, true)
            };

            BillValidator validator = new BillValidator();

            // Act
            ValidationResult result =
                validator.Validate(bill, attendees);

            // Assert
            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void Validate_ValidBill_ReturnsValid()
        {
            // Arrange
            Bill bill = new Bill(100m, 10m, TipMode.Percent, 15m);
            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true),
                new Attendee("Mary", 1, true)
            };

            BillValidator validator = new BillValidator();

            // Act
            ValidationResult result =
                validator.Validate(bill, attendees);

            // Assert
            Assert.IsTrue(result.IsValid);
        }
    }
}
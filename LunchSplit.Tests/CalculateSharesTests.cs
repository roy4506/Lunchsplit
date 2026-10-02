using Microsoft.VisualStudio.TestTools.UnitTesting;
using LunchSplit.core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LunchSplit.Tests
{
    [TestClass]
    public class CalculateSharesTests
    {
        [TestMethod]
        public void CalculateShares_EqualSplit_ApportionsEvenly()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(90m, 0m, TipMode.None, 0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true),
                new Attendee("Mary", 1, true),
                new Attendee("Bob", 1, true)
            };

            // Act
            List<Share> result =
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(30m, result[0].Amount);
            Assert.AreEqual(30m, result[1].Amount);
            Assert.AreEqual(30m, result[2].Amount);
        }

        [TestMethod]
        public void CalculateShares_ProportionalSplit_ApportionsWeighted()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(90m, 0m, TipMode.None, 0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 2, true),
                new Attendee("Mary", 1, true)
            };

            // Act
            List<Share> result =
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(60m, result[0].Amount);
            Assert.AreEqual(30m, result[1].Amount);
        }

        [TestMethod]
        public void CalculateShares_ExcludedAttendee_ApportionsZero()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(100m, 0m, TipMode.None, 0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true),
                new Attendee("Mary", 1, false)
            };

            // Act
            List<Share> result =
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(100m, result[0].Amount);
            Assert.AreEqual(0m, result[1].Amount);
        }

        [TestMethod]
        public void CalculateShares_TaxAndPercentTip_ApportionsTotal()
        {
            // Arrange
            Splitter splitter = new Splitter();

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

            // Act
            List<Share> result =
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(
                128m,
                result.Sum(s => s.Amount));
        }

        [TestMethod]
        public void CalculateShares_TaxAndFixedTip_ApportionsTotal()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(
                    100m,
                    13m,
                    TipMode.Fixed,
                    20m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, true),
                new Attendee("Mary", 1, true)
            };

            // Act
            List<Share> result =
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(
                133m,
                result.Sum(s => s.Amount));
        }

        [TestMethod]
        public void CalculateShares_AllAttendeesExcluded_ThrowsException()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(100m, 0m, TipMode.None, 0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 1, false),
                new Attendee("Mary", 1, false)
            };

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() =>
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers));
        }

        [TestMethod]
        public void CalculateShares_TotalWeightsZero_ThrowsException()
        {
            // Arrange
            Splitter splitter = new Splitter();

            Bill bill =
                new Bill(100m, 0m, TipMode.None, 0m);

            List<Attendee> attendees = new()
            {
                new Attendee("John", 0, true),
                new Attendee("Mary", 0, true)
            };

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() =>
                splitter.CalculateShares(
                    bill,
                    attendees,
                    RoundingMode.Bankers));
        }
    }
}
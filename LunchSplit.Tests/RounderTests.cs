using Microsoft.VisualStudio.TestTools.UnitTesting;
using LunchSplit.core;

namespace LunchSplit.Tests
{
    [TestClass]
    public class RounderTests
    {
        [TestMethod]
        public void RoundShares_NoRounding_PreservesRawDecimals()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>
            {
                new Share("John", 10.333m),
                new Share("Mary", 20.667m)
            };

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.None);

            // Assert
            Assert.AreEqual(10.333m, result[0].Amount);
            Assert.AreEqual(20.667m, result[1].Amount);
        }

        [TestMethod]
        public void RoundShares_BankersRounding_RoundsToNearestEven()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>
            {
                new Share("John", 10.325m),
                new Share("Mary", 10.335m)
            };

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(10.32m, result[0].Amount);
            Assert.AreEqual(10.34m, result[1].Amount);
        }

        [TestMethod]
        public void RoundShares_RoundUp_AppliesCeilingToCents()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>
            {
                new Share("John", 10.331m)
            };

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.RoundUp);

            // Assert
            Assert.AreEqual(10.34m, result[0].Amount);
        }

        [TestMethod]
        public void RoundShares_RoundDown_AppliesFloorToCents()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>
            {
                new Share("John", 10.339m)
            };

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.RoundDown);

            // Assert
            Assert.AreEqual(10.33m, result[0].Amount);
        }

        [TestMethod]
        public void RoundShares_UnevenSplit_ReconcilesRemainder()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>
            {
                new Share("John", 10m / 3m),
                new Share("Mary", 10m / 3m),
                new Share("Bob", 10m / 3m)
            };

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(10.00m, result.Sum(x => x.Amount));
            Assert.AreEqual(3.34m, result[0].Amount);
            Assert.AreEqual(3.33m, result[1].Amount);
            Assert.AreEqual(3.33m, result[2].Amount);
        }

        [TestMethod]
        public void RoundShares_EmptyShareCollection_ReturnsEmpty()
        {
            // Arrange
            Rounder rounder = new Rounder();
            List<Share> shares = new List<Share>();

            // Act
            List<Share> result =
                rounder.RoundShares(shares, RoundingMode.Bankers);

            // Assert
            Assert.AreEqual(0, result.Count);
        }
    }
}
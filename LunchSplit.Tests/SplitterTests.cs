using Microsoft.VisualStudio.TestTools.UnitTesting;
using LunchSplit.core;

namespace LunchSplit.Tests
{
    [TestClass]
    public class SplitterTests
    {
        [TestMethod]
        public void ComputeTip_NoTipMode_ReturnsZero()
        {
            // Arrange
            Splitter splitter = new Splitter();

            // Act
            decimal result = splitter.ComputeTip(100m, TipMode.None, 0m);

            // Assert
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        public void ComputeTip_PercentTipMode_ReturnsCorrectPercent()
        {
            // Arrange
            Splitter splitter = new Splitter();

            // Act
            decimal result = splitter.ComputeTip(120m, TipMode.Percent, 15m);

            // Assert
            Assert.AreEqual(18m, result);
        }

        [TestMethod]
        public void ComputeTip_FixedTipMode_ReturnsFixedAmount()
        {
            // Arrange
            Splitter splitter = new Splitter();

            // Act
            decimal result = splitter.ComputeTip(100m, TipMode.Fixed, 15m);

            // Assert
            Assert.AreEqual(15m, result);
        }

        [TestMethod]
        public void ComputeTip_NegativeSubtotal_ThrowsException()
        {
            // Arrange
            Splitter splitter = new Splitter();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                splitter.ComputeTip(-100m, TipMode.Percent, 15m));
        }

        [TestMethod]
        public void ComputeTip_NegativeFixedTip_ThrowsException()
        {
            // Arrange
            Splitter splitter = new Splitter();

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                splitter.ComputeTip(100m, TipMode.Fixed, -15m));
        }
    }
}
using Xunit;
using Supermarket.Server.Strategies;
using Supermarket.Shared.Models;

namespace Supermarket.Tests.StrategiesTests
{
    public class DiscountCardStrategyTests
    {
        [Fact]
        public void Calculate_WithDiscountCard_ReturnsCorrectDiscount()
        {
            // Arrange
            var strategy = new DiscountCardStrategy();
            var card = new Card
            {
                CardType = "Discount",
                DiscountPercent = 10.0m,
                IsActive = true
            };
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = strategy.Calculate(card, totalSum);

            // Assert
            Assert.Equal(100m, discountAmount); // 10% от 1000 = 100
            Assert.Equal(0, bonusUsed);
            Assert.Equal(0, bonusEarned);
        }

        [Fact]
        public void Calculate_WithNullCard_ReturnsZeroDiscount()
        {
            // Arrange
            var strategy = new DiscountCardStrategy();
            Card card = null;
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = strategy.Calculate(card, totalSum);

            // Assert
            Assert.Equal(0, discountAmount);
            Assert.Equal(0, bonusUsed);
            Assert.Equal(0, bonusEarned);
        }

        [Fact]
        public void Calculate_WithBonusCard_ReturnsZeroDiscount()
        {
            // Arrange
            var strategy = new DiscountCardStrategy();
            var card = new Card
            {
                CardType = "Bonus",
                BonusBalance = 100
            };
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = strategy.Calculate(card, totalSum);

            // Assert
            Assert.Equal(0, discountAmount);
            Assert.Equal(0, bonusUsed);
            Assert.Equal(0, bonusEarned);
        }
    }
}
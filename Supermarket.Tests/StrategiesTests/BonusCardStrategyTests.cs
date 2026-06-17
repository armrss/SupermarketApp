using Xunit;
using Supermarket.Server.Strategies;
using Supermarket.Shared.Models;

namespace Supermarket.Tests.StrategiesTests
{
    public class BonusCardStrategyTests
    {
        [Fact]
        public void Calculate_WithBonusCard_ReturnsCorrectBonus()
        {
            // Arrange
            var strategy = new BonusCardStrategy();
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
            Assert.Equal(50, bonusEarned); // 5% от 1000 = 50
        }

        [Fact]
        public void Calculate_WithNullCard_ReturnsZeroBonus()
        {
            // Arrange
            var strategy = new BonusCardStrategy();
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
        public void Calculate_WithDiscountCard_ReturnsZeroBonus()
        {
            // Arrange
            var strategy = new BonusCardStrategy();
            var card = new Card
            {
                CardType = "Discount",
                DiscountPercent = 10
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
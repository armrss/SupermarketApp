using Xunit;
using Supermarket.Server.Strategies;
using Supermarket.Shared.Models;

namespace Supermarket.Tests.StrategiesTests
{
    public class DiscountContextTests
    {
        [Fact]
        public void Apply_WithDiscountCard_ReturnsDiscount()
        {
            // Arrange
            var context = new DiscountContext();
            var card = new Card
            {
                CardType = "Discount",
                DiscountPercent = 10m
            };
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = context.Apply(card, totalSum);

            // Assert
            Assert.Equal(100m, discountAmount);
            Assert.Equal(0, bonusUsed);
            Assert.Equal(0, bonusEarned);
        }

        [Fact]
        public void Apply_WithBonusCard_ReturnsBonus()
        {
            // Arrange
            var context = new DiscountContext();
            var card = new Card
            {
                CardType = "Bonus",
                BonusBalance = 100
            };
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = context.Apply(card, totalSum);

            // Assert
            Assert.Equal(0, discountAmount);
            Assert.Equal(0, bonusUsed);
            Assert.Equal(50, bonusEarned);
        }

        [Fact]
        public void Apply_WithNullCard_ReturnsZero()
        {
            // Arrange
            var context = new DiscountContext();
            Card card = null;
            decimal totalSum = 1000m;

            // Act
            var (discountAmount, bonusUsed, bonusEarned) = context.Apply(card, totalSum);

            // Assert
            Assert.Equal(0, discountAmount);
            Assert.Equal(0, bonusUsed);
            Assert.Equal(0, bonusEarned);
        }
    }
}
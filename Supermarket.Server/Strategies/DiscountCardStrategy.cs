using Supermarket.Shared.Models;

namespace Supermarket.Server.Strategies
{
    public class DiscountCardStrategy : IDiscountStrategy
    {
        public (decimal discountAmount, int bonusUsed, int bonusEarned) Calculate(Card card, decimal totalSum)
        {
            if (card == null || card.CardType != "Discount")
                return (0, 0, 0);

            decimal discountAmount = totalSum * (card.DiscountPercent ?? 0) / 100;
            return (discountAmount, 0, 0);
        }
    }
}
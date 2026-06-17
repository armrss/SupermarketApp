using Supermarket.Shared.Models;

namespace Supermarket.Server.Strategies
{
    public class DiscountContext
    {
        private readonly IDiscountStrategy _discountStrategy;
        private readonly IDiscountStrategy _bonusStrategy;

        public DiscountContext()
        {
            _discountStrategy = new DiscountCardStrategy();
            _bonusStrategy = new BonusCardStrategy();
        }

        public (decimal discountAmount, int bonusUsed, int bonusEarned) Apply(Card card, decimal totalSum)
        {
            if (card == null) return (0, 0, 0);
            return card.CardType switch
            {
                "Discount" => _discountStrategy.Calculate(card, totalSum),
                "Bonus" => _bonusStrategy.Calculate(card, totalSum),
                _ => (0, 0, 0)
            };
        }
    }
}
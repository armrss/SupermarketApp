using Supermarket.Shared.Models;

namespace Supermarket.Server.Strategies
{
    public class BonusCardStrategy : IDiscountStrategy
    {
        public (decimal discountAmount, int bonusUsed, int bonusEarned) Calculate(Card card, decimal totalSum)
        {
            if (card == null || card.CardType != "Bonus")
                return (0, 0, 0);

            int bonusEarned = (int)(totalSum * 0.05m); // 5% бонусов от суммы
            int bonusUsed = 0;
            // Можно добавить логику списания бонусов, но для простоты пока без
            return (0, bonusUsed, bonusEarned);
        }
    }
}
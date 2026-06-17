using Supermarket.Shared.Models;

namespace Supermarket.Server.Strategies
{
    public interface IDiscountStrategy
    {
        (decimal discountAmount, int bonusUsed, int bonusEarned) Calculate(Card card, decimal totalSum);
    }
}
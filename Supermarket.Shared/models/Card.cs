namespace Supermarket.Shared.Models
{
    public class Card
    {
        public int Id { get; set; }
        public string CardNumber { get; set; } = "";
        public int CustomerId { get; set; }
        public string CardType { get; set; } = ""; // "Discount" или "Bonus"
        public decimal? DiscountPercent { get; set; }
        public int? BonusBalance { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime ValidUntil { get; set; } = DateTime.Now.AddYears(1);
    }
}
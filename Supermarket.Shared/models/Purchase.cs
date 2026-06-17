namespace Supermarket.Shared.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalSum { get; set; }
        public decimal DiscountAmount { get; set; }
        public int BonusUsed { get; set; }
        public int BonusEarned { get; set; }
        public int? CustomerId { get; set; }
        public int? CardId { get; set; }
        public int UserId { get; set; }
    }
}
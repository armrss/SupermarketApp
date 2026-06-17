namespace Supermarket.Shared.Models
{
    public class PurchaseItem
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int ProductId { get; set; }
        public double Quantity { get; set; }
        public decimal PriceAtSale { get; set; }
    }
}
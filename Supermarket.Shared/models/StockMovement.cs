namespace Supermarket.Shared.Models
{
    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public double Quantity { get; set; }
        public string MovementType { get; set; } = ""; // "In" или "Out"
        public DateTime Date { get; set; } = DateTime.Now;
        public int UserId { get; set; }
    }
}
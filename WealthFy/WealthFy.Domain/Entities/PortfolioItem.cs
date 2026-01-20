namespace WealthFy.Domain.Entities
{
    public class PortfolioItem
    {
        public Guid Id { get; set; }
        public Guid PortfolioId { get; set; }
        public virtual Portfolio Portfolio { get; set; }
        public Guid AssetId { get; set; }
        public virtual Asset Asset { get; set; }
        public decimal Quantity { get; set; }
        public decimal AverageBuyPrice { get; set; }
        public decimal TotalCost => Quantity * AverageBuyPrice;
        public DateTime? BuyDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

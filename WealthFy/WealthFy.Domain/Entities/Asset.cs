using WealthFy.Domain.Enums;
namespace WealthFy.Domain.Entities
{
    public class Asset
    {
        public required Guid Id { get; set; }
        public required string Symbol { get; set; }
        public required string Name { get; set; }
        public required AssetType Type { get; set; }
        public required Currency QuoteCurrency { get; set; }

        // TimeStamps
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public virtual ICollection<PortfolioItem> PortfolioItems { get; set; } = new List<PortfolioItem>();
    }
}
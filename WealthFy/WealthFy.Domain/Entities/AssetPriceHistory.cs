using WealthFy.Domain.Enums;
namespace WealthFy.Domain.Entities
{
    public class AssetPriceHistory
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public virtual Asset Asset { get; set; } 
        public DateTime Date { get; set; }
        public decimal ClosePrice { get; set; }
        public decimal? OpenPrice { get; set; }
        public decimal? HighPrice { get; set; }
        public decimal? LowPrice { get; set; }
        public decimal? Volume { get; set; }
        public Currency Currency { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

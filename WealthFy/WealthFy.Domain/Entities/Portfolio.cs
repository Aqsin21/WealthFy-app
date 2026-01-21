using WealthFy.Domain.Enums;
namespace WealthFy.Domain.Entities
{
    public class Portfolio
    {
        //Basic Info
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public required string Name { get; set; } 
        public string? Description { get; set; }
        public decimal InitialCapital { get; set; }

        //Timestamp
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        //Currency Enum
        public required Currency Currency { get; set; }
        // Navigation
        public virtual AppUser User { get; set; } 
        public virtual ICollection<PortfolioItem> Items { get; set; } = new List<PortfolioItem>();
    }
}

using WealthFy.Domain.Enums;
namespace WealthFy.Domain.Entities
{
    public class Simulation
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public virtual AppUser User { get; set; }
        public Guid PortfolioId { get; set; }
        public virtual Portfolio Portfolio { get; set; }
        public required string Name { get; set; }
        public required SimulationType Type { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ParametersJson { get; set; }
        public DateTime RunDate { get; set; } = DateTime.UtcNow;
        public string? ResultJson { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Notes { get; set; }
    }
}

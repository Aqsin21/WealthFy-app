using Microsoft.AspNetCore.Identity;

namespace WealthFy.Domain.Entities
{
    public class AppUser:IdentityUser<Guid>
    {
        // BasicInfo
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        // Timstamps
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        //  Status
        public bool IsActive { get; set; }

        // Navigation Properties
        public virtual ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
        public virtual ICollection<Simulation> Simulations { get; set; } = new List<Simulation>();
        // Computed Property 
        public string FullName => $"{FirstName} {LastName}";
        protected AppUser() { }

    }
}

using Microsoft.AspNetCore.Identity;

namespace zeynerp.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? TenantId { get; set; }

        // Navigation properties
        public Tenant Tenant { get; set; } = null!;
    }
}
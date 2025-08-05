using zeynerp.Domain.Entities.Base;
using zeynerp.Domain.Entities.Identity;

namespace zeynerp.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string CompanyName { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
 
        // Navigation properties
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}
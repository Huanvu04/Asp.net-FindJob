using Microsoft.AspNetCore.Identity;

namespace FindJob.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}

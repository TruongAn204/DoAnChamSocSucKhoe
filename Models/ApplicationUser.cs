using Microsoft.AspNetCore.Identity;

namespace DoAnChamSocSucKhoe.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
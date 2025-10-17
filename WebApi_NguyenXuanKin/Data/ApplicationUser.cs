using Microsoft.AspNetCore.Identity;

namespace WebApi_NguyenXuanKin.Data
{
    public class ApplicationUser :IdentityUser
    {
        public string FirstName { get; set; } =null!;
        public string LastName { get; set; } = null!;


    }
}

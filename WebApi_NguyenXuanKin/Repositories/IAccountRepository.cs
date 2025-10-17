using Microsoft.AspNetCore.Identity;
using WebApi_NguyenXuanKin.Models;

namespace WebApi_NguyenXuanKin.Repositories
{
    public interface IAccountRepository
    {
        Task<string> SignInAsync(SignInModel model);
        Task<IdentityResult> SignUpAsync(SignUpModel model);
    }
}

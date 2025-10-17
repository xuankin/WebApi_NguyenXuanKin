using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_NguyenXuanKin.Models;
using WebApi_NguyenXuanKin.Repositories;

namespace WebApi_NguyenXuanKin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository repo;

        public AccountController(IAccountRepository repository)
        {
            repo = repository;
        }
        [HttpPost("SignUp")]
        public async Task<IActionResult> SingUp(SignUpModel model)
        {
            try
            {
                var result = await repo.SignUpAsync(model);
                if (result.Succeeded)
                {
                    return Ok("User registered successfully.");
                }
                else
                {
                    return BadRequest(result.Errors);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn(SignInModel model)
        {
            try
            {
                var token = await repo.SignInAsync(model);
                if (string.IsNullOrEmpty(token))
                {
                    return Unauthorized("Invalid Email or Password.");
                }
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

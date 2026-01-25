using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WealthFy.API.Models.Dtos;
using WealthFy.Application.Services.Abstract;
using WealthFy.Domain.Entities;

namespace WealthFy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AccountController(
         UserManager<AppUser> userManager,
         SignInManager<AppUser> signInManager,
         ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(new
            {
                Message = "Register is Successfull",

            });

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user=await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return Unauthorized("Invalid Email or Password");
            var result= await _signInManager.CheckPasswordSignInAsync(user,dto.Password, false);
            if (!result.Succeeded) return Unauthorized("Invalid Email or Password");
            var token = _tokenService.CreateToken(user);
            return Ok(new {token});
        }
    }
}

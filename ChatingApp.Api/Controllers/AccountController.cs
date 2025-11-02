using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ChatingApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("Register")] 
        public async Task<ActionResult> Register(RegisterDto registerDto)
        {
            if (await _accountService.UserExistsAsync(registerDto.UserName))
                return BadRequest("User Is Taken");
             var Result= await _accountService.RegisterAsync(registerDto);
            if (!Result.IsSuccess)
                return BadRequest(Result.Message);
            return Ok(Result.User);
        }
        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginDto loginDto)  //usrename=nourhan   pass=Rko@123
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            var result= await _accountService.LoginAsync(loginDto);
            if(!result.IsSuccess) 
                return BadRequest($"Failed to login {result.Message}");
            return Ok(result.User);
        }
    }
}

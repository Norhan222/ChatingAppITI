using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using ChatingApp.Domain;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AccountService(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager,ITokenService tokenService)
        {
           _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        public async Task<ResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.UserName == loginDto.UserName.ToLower());
            if (user is null)
                return new ResponseDto { IsSuccess = false ,Message="Invaild UserName "};
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded) return new ResponseDto { IsSuccess=false,Message="Incorrect Password"};
            return new ResponseDto
            {
                IsSuccess = true,
                User = new UserDto
                {
                    UserName = user.UserName,
                    Token =await _tokenService.CreateTokenAsync(user),
                    KnownAs = user.KnownAs,
                    Gender = user.Gender
                }

            };
        }

        public async Task<ResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = registerDto.Adapt<AppUser>();
            user.UserName = registerDto.UserName.ToLower();

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded) return new ResponseDto { IsSuccess = false, Message = "Registration Faild" };
            return new ResponseDto
            {
                IsSuccess = true,
                Message = "Registration Succeesd",
                User= new UserDto
                {
                    UserName = user.UserName,
                    KnownAs = user.KnownAs,
                    Gender = user.Gender
                }
            };
        }
        public async Task<bool> UserExistsAsync(string username)
        {
            return await _userManager.Users.AnyAsync(u => u.UserName == username.ToLower());
        }
    }
}

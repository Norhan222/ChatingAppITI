using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using ChatingApp.Application.Services;
using ChatingApp.Domain;
using ChatingApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatingApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{username}")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<AppUser>> GetUser(string username)
        {
            var user = await _userService.GetUserByName(username);
            if (user == null)
                return NotFound();
            return Ok(user);
        }
        [HttpPut]
        [Authorize]
        public async Task<ActionResult> UpdateMember(MemberUpdateDto model)
        {
                 var username = User.FindFirstValue(ClaimTypes.Name);
                 var Result= await  _userService.UpdateMember(model,username);
                 if (Result)
                    return NoContent();
                return BadRequest("Faild To Update User");
        }


        [HttpPost("add-photo")]
        [Authorize]
        public async Task<ActionResult> AddPhoto(IFormFile file)
        {
            var username =User.FindFirstValue(ClaimTypes.Name);

            if (file == null || file.Length == 0)
                return BadRequest("No File Uploaded");
            string FolderPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot//Images");
            string FileName = $"{Guid.NewGuid()} {file.FileName}";
            string FilePath = Path.Combine(FolderPath, FileName);
            using var filestream = new FileStream(FilePath, FileMode.Create);
            await file.CopyToAsync(filestream);
           await _userService.UpdatePhote(FileName,username);
            return Ok();
        }
       
    }
}

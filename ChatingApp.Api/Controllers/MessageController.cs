using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using ChatingApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatingApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
           _messageService = messageService;
        }

        [HttpPost("AddMessage")]
        [Authorize]
        public async Task<ActionResult> AddMessage(CreateMessageDto createMessageDto)
        {
            var senderUsername = User.FindFirstValue(ClaimTypes.Name);
            createMessageDto.SenderUserName = senderUsername;
             var result =await _messageService.AddMessageAsync(createMessageDto);
            if(result)
                return Ok();
            return BadRequest();
        }
        [HttpGet("GetAllMessages")]
        [Authorize]
        public async Task<ActionResult> GetMessagesForUser()
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            var messages = await _messageService.GetAllMessagesForUser(userName);
            return Ok(messages);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<MessageDto>>>  GetMessages([FromQuery]string recipentUser)
        {
            var username=User.FindFirstValue(ClaimTypes.Name);
           var messages= await _messageService.GetAllMessagesAsync(username, recipentUser);
            return Ok(messages);
        }

    }
}

using ChatingApp.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Common
{
    public interface IMessageService
    {
        public Task<bool> AddMessageAsync(CreateMessageDto createMessageDto);

        public Task DeleteMessageAsync(int id);

        public Task<IEnumerable<MessageDto>> GetAllMessagesAsync(string currentUser,string recepientUser);

        public  Task<IEnumerable<MessageDto>> GetAllMessagesForUser(string username);

    }
}

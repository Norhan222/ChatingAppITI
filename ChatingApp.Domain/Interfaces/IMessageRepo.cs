using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Domain.Interfaces
{
    public interface IMessageRepo
    {
        void AddMessage(Message message);
        void DeleteMessage(Message message);
        Task<Message> GetMessageAsync(int id);
        Task<IEnumerable<Message>> GetMessageForUser(string username);
        Task<IEnumerable<Message>> GetMessageThread(string currentUserName, string recipientUserName);

    }
}

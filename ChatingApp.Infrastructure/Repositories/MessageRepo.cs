using ChatingApp.Domain;
using ChatingApp.Domain.Interfaces;
using ChatingApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Infrastructure.Repositories
{
    public class MessageRepo : IMessageRepo
    {
        private readonly ChatDbContext _dbContext;

        public MessageRepo(ChatDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public void AddMessage(Message message)
        {
           _dbContext.Messages.Add(message);
        }

        public void DeleteMessage(Message message)
        {
            _dbContext.Messages.Remove(message);
        }

        public async Task<Message> GetMessageAsync(int id)
        {
           return await _dbContext.Messages.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Message>> GetMessageForUser(string username)
        {
          return await _dbContext.Messages.Where(m=>m.SenderUserName==username).ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetMessageThread(string currentUserName, string recipientUserName)
        {
            return await _dbContext.Messages.Where(m => m.SenderUserName == currentUserName && m.RecipientUserName == recipientUserName).ToListAsync();
        }
    }
}

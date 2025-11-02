using ChatingApp.Application.Common;
using ChatingApp.Domain.Interfaces;
using ChatingApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ChatDbContext _context;
        private readonly IUserRepo userRepo;
        private readonly IMessageRepo messageRepo;


        public UnitOfWork(ChatDbContext context)
        {
            _context = context;
        }
        public IUserRepo UserRepo => userRepo == null?new UserRepo(_context): userRepo;
        public IMessageRepo MessageRepo => messageRepo == null ? new MessageRepo(_context) : messageRepo;

        public async Task<bool> Complete()
        {
           return await _context.SaveChangesAsync()>0;
        }
    }
}

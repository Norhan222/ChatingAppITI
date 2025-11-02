using ChatingApp.Application.Common;
using ChatingApp.Domain;
using ChatingApp.Infrastructure.Data;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Infrastructure.Repositories
{
    public class UserRepo : IUserRepo
    {
        private readonly ChatDbContext _context;

        public UserRepo(ChatDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<AppUser>> GetUsersAsync()
        {
            return await _context.Users.Include(u=>u.Photo).ToListAsync();
        }

        public async Task<AppUser> GetUserByIdAsync(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<AppUser> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.Include(u => u.Photo).FirstOrDefaultAsync(u => u.UserName == username);
        }

        public void Update(AppUser user)
        {
            _context.Update(user);
        }

        public void AddPhoto(Photo photo)
        {
            _context.Photos.Add(photo);
        }
    }
}

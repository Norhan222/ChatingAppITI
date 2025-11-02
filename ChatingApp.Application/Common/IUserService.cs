using ChatingApp.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Common
{
    public interface IUserService
    {
        Task<IEnumerable<MemberDto>> GetAllUsersAsync();

        Task<MemberDto> GetUserByName(string UserName);

        Task<bool> UpdateMember(MemberUpdateDto updateDto,string username);

        public Task UpdatePhote(string imageUrl, string userName);

    }
}

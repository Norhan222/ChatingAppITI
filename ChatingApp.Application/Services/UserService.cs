using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using Microsoft.AspNetCore.Identity;

using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ChatingApp.Domain;

namespace ChatingApp.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<MemberDto>> GetAllUsersAsync()
        {
            var users=await _unitOfWork.UserRepo.GetUsersAsync();
            var mappedUsers=users.Adapt<IEnumerable<MemberDto>>();
            return mappedUsers;
        }

        public async Task<MemberDto> GetUserByName(string UserName)
        {
             var user= await _unitOfWork.UserRepo.GetUserByUsernameAsync(UserName);
             var mappedUser=user.Adapt<MemberDto>();
            mappedUser.ImageUrl=$"http://localhost:5277/Images/{user.Photo?.ImageUrl}";
            return mappedUser;
        }

        public async Task<bool> UpdateMember(MemberUpdateDto updateDto,string username)
        {
           var user= await _unitOfWork.UserRepo.GetUserByUsernameAsync(username);
            user.KnownAs = updateDto.KnownAS;
            user.Bio=updateDto.Bio;
            _unitOfWork.UserRepo.Update(user);
            if (await _unitOfWork.Complete())
                return true;
            return false;
        }

        public async Task UpdatePhote(string imageUrl,string userName)
        {
            var user =await _unitOfWork.UserRepo.GetUserByUsernameAsync(userName);
            var photo = new Photo
            {
                ImageUrl = imageUrl,
                AppUserId = user.Id
            };
            _unitOfWork.UserRepo.AddPhoto(photo);
            await _unitOfWork.Complete();
        }
    }
}

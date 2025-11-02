using ChatingApp.Application.Common;
using ChatingApp.Application.Dtos;
using ChatingApp.Domain;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MessageService(IUnitOfWork unitOfWork)
        {
           _unitOfWork = unitOfWork;
        }
        public async Task<bool> AddMessageAsync(CreateMessageDto createMessageDto)
        {
            var sender = await _unitOfWork.UserRepo.GetUserByUsernameAsync(createMessageDto.SenderUserName);
            var resepient =await _unitOfWork.UserRepo.GetUserByUsernameAsync(createMessageDto.RecipientUserName);
            var message = new Message()
            {
                Sender = sender,
                SenderUserName= sender.UserName,
                Recipient = resepient,
                RecipientUserName = resepient.UserName,
                Content =createMessageDto.Content


            };
            _unitOfWork.MessageRepo.AddMessage(message);
            if (await _unitOfWork.Complete())
                return true;
            return false;
        }

        public async Task DeleteMessageAsync(int id)
        {
           var message =await _unitOfWork.MessageRepo.GetMessageAsync(id);
            if(message != null)
            {
                _unitOfWork.MessageRepo.DeleteMessage(message);
                await _unitOfWork.Complete();
            }

        }

        public async Task<IEnumerable<MessageDto>> GetAllMessagesAsync(string currentUser, string recepientUser)
        {
          var Messages=await _unitOfWork.MessageRepo.GetMessageThread(currentUser, recepientUser);
            var mappedMessages = Messages.Adapt<IEnumerable<MessageDto>>();
            return mappedMessages;
        }

        public async Task<IEnumerable<MessageDto>> GetAllMessagesForUser(string username)
        {
            var messages=await _unitOfWork.MessageRepo.GetMessageForUser(username);
            var mappedMessages = messages.Adapt<IEnumerable<MessageDto>>();
            return mappedMessages;
        }
    }
}

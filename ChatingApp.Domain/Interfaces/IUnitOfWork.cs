using ChatingApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Common
{
    public interface IUnitOfWork
    {
        IUserRepo UserRepo { get; }
        IMessageRepo MessageRepo { get; }
        Task<bool> Complete();

    }
}

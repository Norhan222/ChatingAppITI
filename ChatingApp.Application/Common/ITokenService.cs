using ChatingApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Common
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(AppUser user);

    }
}

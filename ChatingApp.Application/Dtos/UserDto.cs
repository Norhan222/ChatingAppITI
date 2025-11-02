using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Dtos
{
    public class UserDto
    {
        public string UserName { get; set; }
        public string? KnownAs { get; set; }
        public string Token { get; set; }
        public string Gender { get; set; }

    }
}

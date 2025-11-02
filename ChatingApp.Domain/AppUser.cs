using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Domain
{
    public class AppUser:IdentityUser
    {
        public DateTime DateOfBirth { get; set; }
        [MaxLength(50)]
        public string? KnownAs { get; set; }
        public string Gender { get; set; }
        public string? Bio { get; set; }
        public DateTime LastActive { get; set; }

        public ICollection<Message> MessagesSent { get; set; } 
        public ICollection<Message> MessagesReceived { get; set; }
        public Photo? Photo { get; set; }


    }
}

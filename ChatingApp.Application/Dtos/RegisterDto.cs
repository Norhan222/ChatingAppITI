using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Application.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string UserName { get; set; }
        public string? KnownAs { get; set; }
        [Required]
        public string Gender { get; set; }
        public string? Bio { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [StringLength(8, MinimumLength = 4)]
        public string Password { get; set; }
    }
}

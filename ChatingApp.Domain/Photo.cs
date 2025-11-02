using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Domain
{
    public class Photo
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

    }
}

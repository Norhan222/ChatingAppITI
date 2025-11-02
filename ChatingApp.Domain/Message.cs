using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Domain
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public string? SenderUserName { get; set; }
        public AppUser Sender { get; set; }
        public string RecipientId { get; set; }
        public string? RecipientUserName { get; set; }
        public AppUser Recipient { get; set; }
        public string Content { get; set; }
        public DateTime MessageSent { get; set; } = DateTime.UtcNow;
        public DateTime? DateRead { get; set; }
        public bool SenderDeleted { get; set; }
        public bool RecipientDeleted { get; set; }
    }
}

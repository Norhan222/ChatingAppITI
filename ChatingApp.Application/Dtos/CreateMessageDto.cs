using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChatingApp.Application.Dtos
{
    public class CreateMessageDto
    {
        [JsonIgnore]
        public string? SenderUserName { get; set; }
        public string RecipientUserName { get; set; }
        public string Content { get; set; }
    }
}

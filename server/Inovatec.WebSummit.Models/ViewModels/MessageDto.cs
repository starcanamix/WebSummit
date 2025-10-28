using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inovatec.WebSummit.Models.ViewModels
{
    public class MessageDto
    {
        public long Id { get; set; }

        public long ChatId { get; set; }

        public long SenderId { get; set; }

        public string Content { get; set; }

        public DateTime Timestamp { get; set; }

        public UserDto Sender { get; set; }
    }
}

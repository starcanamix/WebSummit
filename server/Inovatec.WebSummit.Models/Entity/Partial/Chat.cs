using System.ComponentModel.DataAnnotations.Schema;

namespace Inovatec.WebSummit.Models.Entity
{
    public partial class Chat
    {
        [NotMapped]
        public IEnumerable<User> Users => ChatParticipants.Select(cp => cp.User);
    }
}

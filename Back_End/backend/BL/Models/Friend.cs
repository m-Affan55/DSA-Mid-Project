using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL.Models
{
    using System;

    namespace backend.Models
    {
        public class Friend
        {
            public int FriendshipId { get; set; }
            public int User1Id { get; set; }
            public int User2Id { get; set; }
            public string Username { get; set; }
            public string Bio { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL.Models
{
    public class FriendRequest
    {
        public int RequestId { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string FromUsername { get; set; }
        public string Bio { get; set; }
        public string Status { get; set; } // "pending", "accepted", "rejected"
        public DateTime SentAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}

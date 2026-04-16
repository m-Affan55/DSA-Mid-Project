using System;

namespace backend.BL.Models
{
    public class HistoryAction
    {
        public int UserId { get; set; }
        public int PostId { get; set; }
        public string ActionType { get; set; } // "LIKE" or "UNLIKE"
        public DateTime Timestamp { get; set; }
    }
}
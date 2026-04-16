using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL
{
    public enum HistoryActionType
    {
        View,
        Like,
        Unlike,
        Comment, // Add comment action to history
        PostDelete // For 'Undo post delete'
    }

    // This is the item pushed onto the Stack for Undo functionality
    public class HistoryItem
    {
        public HistoryActionType ActionType { get; set; }
        public int? PostId { get; set; }
        public int UserId { get; set; }
        public DateTime ActionTimestamp { get; set; } = DateTime.Now;
    }
}

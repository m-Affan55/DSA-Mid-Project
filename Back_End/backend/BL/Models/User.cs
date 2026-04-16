using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Bio { get; set; }
        public string CreatedAt { get; set; }
    }
}

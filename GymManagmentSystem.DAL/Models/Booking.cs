using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{public class Booking:BaseEntity
    {
        public bool IsAttended { get; set; }=false;
        public Member member { get; set; } = null!;
        public int memberId { get; set; }
        public session session { get; set; } = null!;
        public int sessionId { get; set; }
    }
}

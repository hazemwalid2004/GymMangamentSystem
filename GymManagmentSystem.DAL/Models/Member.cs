using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class Member : GymUser
    {
        public String? photo { get; set; } = null!;
        public HealthRecord healthRecord { get; set; } = null!;
        public ICollection<Booking> MemberSessions { get; set; }=null!;
        public ICollection<MemberShip> MemberPlans { get; set; }=null!; 
    }
}

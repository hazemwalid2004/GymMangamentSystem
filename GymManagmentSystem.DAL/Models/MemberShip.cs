using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class MemberShip:BaseEntity 
    {
        public DateTime Enddate { get; set; }
        public Member member { get; set; } = null!;
        public int MemberId     { get; set; }
        public Plan plan { get; set; } = null!;

        public int PlanId { get; set; }
        [NotMapped]
        public string status => Enddate > DateTime.UtcNow ? "Active" : "Expired";
        [NotMapped]
        public bool IsActive => Enddate > DateTime.UtcNow;

    }
}

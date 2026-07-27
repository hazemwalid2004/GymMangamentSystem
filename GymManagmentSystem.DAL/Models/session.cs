using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class session:BaseEntity
    {
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Booking> sessionMembers { get; set; } = null!;
        public Tranier tranier { get; set; } = null!;
        public int trainerId { get; set; }
        public Category Category { get; set; } = null!;
        public int caregoryId { get; set; }

    }
}

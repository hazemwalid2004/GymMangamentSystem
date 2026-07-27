using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class HealthRecord:BaseEntity
    {
        public decimal weight { get; set; }
        public decimal height { get; set; }
        [Required,MaxLength(5)]
        public string bloodType { get; set; }= null!;
        [MaxLength(500)]
        public string? Note { get; set; }
        public Member member { get; set; } = null!;
        public int memberId  { get; set; }
    }
}

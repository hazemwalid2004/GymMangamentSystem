using GymManagmentSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class Tranier:GymUser
    {
         public Specialities specialities {  get; set; }
        public ICollection<session> TraninerSessions { get; set; } = null!;

    }
}

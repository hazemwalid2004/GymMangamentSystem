using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Models
{
    public class Category:BaseEntity
    {
        public string categoryName { get; set; } = null!;
        public ICollection<session> sessions { get; set; } = null!;

    }
}

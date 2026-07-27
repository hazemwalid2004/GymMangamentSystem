using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace GymManagmentSystem.DAL.DbContexts
{
    
    public class GymDbContext: DbContext
    {
        public GymDbContext(DbContextOptions options):base(options) 
        {
        }
       
        #region Dbsets
        public DbSet<Tranier> Traniers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Plan> plans { get; set; }

        public DbSet<session> sessions { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}

using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Confgrations
{
    internal class SessionConfigurations: IEntityTypeConfiguration<session> 
    {
        public void Configure(EntityTypeBuilder<session> builder)
        {
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("SessionCapacityConstarint", "Capacity Between 1 and 25");
                T.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate>StartDate");

                builder.HasOne(x => x.tranier)
                .WithMany(x => x.TraninerSessions)
                .HasForeignKey(x => x.trainerId);

                builder.HasOne(x => x.Category)
                .WithMany(x => x.sessions)
                .HasForeignKey(x => x.caregoryId);
            });
        }
    }
}

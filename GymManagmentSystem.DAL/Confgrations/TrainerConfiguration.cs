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
    internal class TrainerConfiguration:GymUserConfigration<Tranier>, IEntityTypeConfiguration<Tranier>
    {
        public void Configure(EntityTypeBuilder<Tranier> builder)
        {
            builder.Property(x => x.createdAt)
                .HasColumnName("HireDate")
                .HasDefaultValueSql("GETDATE()"); 

            base.Configure(builder);
        }

    }
}

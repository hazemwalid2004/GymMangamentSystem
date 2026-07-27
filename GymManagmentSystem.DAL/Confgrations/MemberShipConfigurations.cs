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
    internal class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip> {
        public void Configure(EntityTypeBuilder<MemberShip> builder) {
            builder.HasKey(m => m.Id);
            builder.Property(x => x.createdAt)
                .HasColumnName("Start Date")
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(m => m.plan)
                .WithMany(p => p.planMembers)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(M => M.member)
                .WithMany(m => m.MemberPlans)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    
}


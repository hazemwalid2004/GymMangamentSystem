using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Confgrations
{
    public class MemberConfigurations:GymUserConfigration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder) {
            builder.Property(x => x.createdAt)
                .HasColumnName("JoinDate")
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.healthRecord)
                .WithOne(x => x.member)
                .HasForeignKey<HealthRecord>(x => x.memberId);

            base.Configure(builder);
        }
    }
}

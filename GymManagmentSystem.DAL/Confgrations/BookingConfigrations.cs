using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Confgrations
{
    internal class BookingConfigrations : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(b => b.Id);
            builder.Property(x => x.createdAt).
                HasColumnName("BookingDate").
                HasDefaultValueSql("GETDATE()");
            #region RelationShips
            builder.HasOne(x => x.session).
                WithMany(x => x.sessionMembers).
                HasForeignKey(x => x.sessionId);

            builder.HasOne(x => x.member).
                WithMany(x => x.MemberSessions).
                HasForeignKey(x => x.memberId);

            builder.HasKey(x => new { x.memberId, x.sessionId });
            #endregion
        }
    }
}

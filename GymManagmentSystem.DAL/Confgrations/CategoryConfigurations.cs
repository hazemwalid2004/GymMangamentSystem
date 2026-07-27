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
    internal class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.categoryName)
                .HasColumnType("varchar")
                .HasMaxLength(20);
            builder.HasData(
                new Category { Id = 1, categoryName = "Cardio" },
                new Category { Id = 2, categoryName = "Yoga" },
                new Category { Id = 3, categoryName = "Strengh" },
                new Category { Id = 4, categoryName = "Boxing" },
                new Category { Id = 5, categoryName = "CrossFit" }
                );

        }
    }
}

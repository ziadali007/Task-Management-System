using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Configurations
{
    public class CategoriesConfiguration : IEntityTypeConfiguration<Categories>
    {
        public void Configure(EntityTypeBuilder<Categories> builder)
        {
            builder.HasMany(c => c.tasks)
                    .WithOne(t => t.Category)
                    .HasForeignKey(t => t.Category_Id)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
        }
    }
}

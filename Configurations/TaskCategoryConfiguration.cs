using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using todotask.Models;

namespace todotask.Configurations
{
    public class TaskCategoryConfiguration : IEntityTypeConfiguration<TaskCategory>
    {
        public void Configure(EntityTypeBuilder<TaskCategory> builder)
        {

            builder.Property(w => w.CreatedAt)
                .HasDefaultValue(DateTime.Now);
        }
    }
}

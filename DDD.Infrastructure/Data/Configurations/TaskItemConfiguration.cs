using DDD.Domain.User;
using DDD.Domain.User.Taskitem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDD.Infrastructure.Data.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(80).IsRequired();

        builder
            .HasMany(t => t.AssignedUsers)
            .WithMany()
            .UsingEntity<TaskItemUser>(
                j => j.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId),
                j => j.HasOne(x => x.TaskItem).WithMany().HasForeignKey(x => x.TaskItemId),
                j =>
                {
                    j.ToTable("TaskItemUsers");
                    j.HasKey(x => new { x.TaskItemId, x.UserId });
                });
    }
}

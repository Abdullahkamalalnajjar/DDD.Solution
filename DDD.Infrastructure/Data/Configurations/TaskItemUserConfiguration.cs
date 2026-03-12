using DDD.Domain.User.Taskitem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDD.Infrastructure.Data;

public class TaskItemUserConfiguration : IEntityTypeConfiguration<TaskItemUser>
{
    public void Configure(EntityTypeBuilder<TaskItemUser> builder)
    {
        builder.HasKey(x => new { x.TaskItemId, x.UserId });

        builder.HasOne(x => x.TaskItem)
            .WithMany()
            .HasForeignKey(x => x.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

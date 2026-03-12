using DDD.Domain.User;
using DDD.Domain.User.Taskitem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDD.Infrastructure.Data;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasMany<User>()
            .WithMany()
            .UsingEntity<TaskItemUser>(
                l => l.HasOne<User>(t => t.User)
                    .WithMany()
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade),
                r => r.HasOne<TaskItem>(t => t.TaskItem)
                    .WithMany()
                    .HasForeignKey(t => t.TaskItemId)
                    .OnDelete(DeleteBehavior.Cascade),
                j => j.HasKey(t => new { t.TaskItemId, t.UserId }));
    }
}
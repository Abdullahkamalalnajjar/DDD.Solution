using DDD.Domain.User;

namespace DDD.Domain.User.Taskitem;

public sealed class TaskItemUser
{
    public Guid TaskItemId { get; private set; }
    public TaskItem TaskItem { get; private set; } = null!;

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    private TaskItemUser()
    {
    }

    public TaskItemUser(Guid taskItemId, Guid userId)
    {
        TaskItemId = taskItemId;
        UserId = userId;
    }
}

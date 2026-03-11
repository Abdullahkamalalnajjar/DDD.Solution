using DDD.Domain.Common;

namespace DDD.Domain.User.Taskitem.Events
{
    public sealed class TaskItemCompleted : DomainEvent
    {
        public Guid TaskItemId { get; }
        public TaskItemCompleted(Guid taskItemId)
        {
            TaskItemId = taskItemId;
        }
    }
}

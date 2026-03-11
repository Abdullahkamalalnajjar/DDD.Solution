using DDD.Domain.Common;

namespace DDD.Domain.User.Taskitem.Events
{
    public class TaskItemCreated : DomainEvent
    {
        public TaskItemCreated(Guid taskItemId)
        {
            TaskItemId = taskItemId;
        }

        public Guid TaskItemId { get; set; }
    }
}

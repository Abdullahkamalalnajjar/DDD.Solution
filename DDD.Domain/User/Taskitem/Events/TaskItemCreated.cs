using DDD.Domain.Common;

namespace DDD.Domain.User.Taskitem.Events
{
    public class TaskItemCreated : DomainEvent
    {
        public Guid TaskItemId { get; set; }
    }
}

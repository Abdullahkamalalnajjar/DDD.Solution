using DDD.Domain.Common;
using DDD.Domain.Enums;

namespace DDD.Domain.User.Taskitem
{
    public class TaskItem : AuditableEntity
    {
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;

        private readonly List<User> _assignedUsers = new();
        public IReadOnlyCollection<User> AssignedUsers => _assignedUsers;

        public TaskItemStatus Status { get; private set; }
    }
}
using DDD.Domain.Common;
using DDD.Domain.Common.Results;
using DDD.Domain.Enums;
using DDD.Domain.User;

namespace DDD.Domain.User.Taskitem
{
    public sealed class TaskItem : AuditableEntity
    {
        public string? Title { get; private set; } 
        public string? Description { get; private set; }
        public TaskItemStatus Status { get; private set; } = TaskItemStatus.Pending;
        private readonly List<User> _assignedUsers = new();
        public IReadOnlyCollection<User> AssignedUsers => _assignedUsers;

        
        private TaskItem(){}
        private TaskItem(Guid id, string title, string description, TaskItemStatus status):base(id)
        {
            Title = title;
            Description = description;
            Status = status;
        }

        public static Result<TaskItem> Create(Guid id, string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return TaskItemsErrors.TitleRequired;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                return TaskItemsErrors.DescriptionRequired; 
            }

            return new TaskItem(id, title, description, TaskItemStatus.Pending);
        }

        public void AssignUser(User user)
        {
            if (_assignedUsers.Any(u => u.Id == user.Id))
            {
                return;
            }

            _assignedUsers.Add(user);
        }

        public void UnassignUser(Guid userId)
        {
            var user = _assignedUsers.FirstOrDefault(u => u.Id == userId);
            if (user is null)
            {
                return;
            }

            _assignedUsers.Remove(user);
        }
        
        
        
    }
    
}

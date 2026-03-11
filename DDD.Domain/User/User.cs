using DDD.Domain.Common;
using DDD.Domain.Enums;
using DDD.Domain.User.Taskitem;

namespace DDD.Domain.User
{
    public class User : Entity
    {
        public string Name { get; private set; }

        public string Email { get; private set; }

        public Role Role { get; private set; }

        private readonly List<TaskItem> _tasks = new();

        public IReadOnlyCollection<TaskItem> Tasks => _tasks;
    }
}
